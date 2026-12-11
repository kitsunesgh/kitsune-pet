using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace KitsunePet
{
    public enum FoxState
    {
        Idle,
        Walk,
        Run,
        Sit,
        Sleep,
        Jump,
        Fall,
        Happy,
        Eat,
        Carried,
        GoingToHide,
        Hidden,
        Peeking,
        WindowPeek,
        ChaseCursor,
        ChaseButterfly,
        ChaseBerry,
        AppInteract,
        Dizzy,
        Startled,
        Stretch,
        Sneeze
    }

    internal sealed class Particle
    {
        public float X, Y, Vx, Vy, Life, MaxLife;
        public Bitmap Sprite;
        public int Scale;
    }

    internal sealed class BerryItem
    {
        public float X, Y, Vx, Vy;
        public bool OnGround;
    }

    internal sealed class ButterflyItem
    {
        public float X, Y, BaseY, SpeedX, Phase, Life;
    }

    public sealed class KitsuneForm : Form
    {
        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out Point lpPoint);

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TRANSPARENT = 0x00000020;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_LAYERED = 0x00080000;
        private const int WS_EX_NOACTIVATE = 0x08000000;
        private const int WM_MOUSEACTIVATE = 0x0021;
        private const int MA_NOACTIVATE = 3;

        private static readonly Color ChromaKey = Color.FromArgb(255, 1, 2, 3);

        private readonly Timer _tickTimer;
        private readonly Timer _windowScanTimer;
        private readonly DesktopScanner _scanner = new DesktopScanner();
        private readonly Random _rng = new Random();
        private readonly NotifyIcon _trayIcon;
        private readonly ContextMenuStrip _menu;

        // Settings
        private int _pixelScale = 3; // 36*3 = 108px wide, 28*3 = 84px tall (plush soft fox!)
        private bool _climbWindows = true;
        private bool _santaHatEnabled = true;
        private bool _clickThroughActive = true;
        private ToolStripMenuItem _miClimb;
        private ToolStripMenuItem _miSantaHat;
        private ToolStripMenuItem _miSound;

        // Multi-monitor virtual desktop bounds (World Coordinates)
        private Rectangle _virtualBounds;

        // Fox Physics & State (stored in Desktop World Coordinates!)
        private FoxState _state = FoxState.Walk;
        private float _x, _y, _vx, _vy;
        private float _fallStartY = 0f;
        private bool _fallTracking = false;
        private bool _sneezeFired = false;
        private int _recentPetCount = 0;
        private float _recentPetResetTimer = 0f;
        private bool _facingRight = true;
        private float _stateTimer = 3.0f;
        private float _animTime = 0f;
        private float _blinkTimer = 3.2f;
        private float _particleTimer = 0f;
        private int _hideSide = 1; // -1 far left monitor edge, +1 far right monitor edge
        private AppKind _currentSurfaceApp = AppKind.Other;
        private IntPtr _currentWindowHandle = IntPtr.Zero;

        // Mouse Interaction Tracking
        private bool _dragging = false;
        private Point _dragOffset;
        private Point _lastCursor;
        private float _cursorIdleSeconds = 0f;
        private float _cursorShakeEnergy = 0f;
        private float _petRubDistance = 0f;
        private float _petCooldown = 0f;

        // Toys & Particles (Desktop World Coordinates)
        private readonly List<Particle> _particles = new List<Particle>();
        private BerryItem _berry = null;
        private ButterflyItem _butterfly = null;

        private int FoxW { get { return FoxSprites.FrameW * _pixelScale; } }
        private int FoxH { get { return FoxSprites.FrameH * _pixelScale; } }
        private int FootPad { get { return 5 * _pixelScale; } }

        public KitsuneForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            ShowInTaskbar = false;
            BackColor = ChromaKey;
            TransparencyKey = ChromaKey;
            DoubleBuffered = true;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);

            SyncVirtualScreenBounds();

            // Spawn fox on primary monitor taskbar
            Rectangle primaryWork = Screen.PrimaryScreen.WorkingArea;
            _x = primaryWork.Left + primaryWork.Width * 0.42f;
            _y = primaryWork.Bottom - FoxH;
            _vx = 95f;
            _state = FoxState.Walk;
            _stateTimer = 4f;

            _menu = BuildContextMenu();
            ContextMenuStrip = _menu;

            _trayIcon = new NotifyIcon
            {
                Icon = FoxSprites.CreateTrayIcon(),
                Text = "Kitsune — Masaüstü Piksel Tilkin (Çoklu Ekran)",
                ContextMenuStrip = _menu,
                Visible = true
            };
            _trayIcon.DoubleClick += (s, e) => CallFoxBack();

            MouseDown += OnFoxMouseDown;
            MouseMove += OnFoxMouseMove;
            MouseUp += OnFoxMouseUp;

            _windowScanTimer = new Timer { Interval = 320 };
            _windowScanTimer.Tick += (s, e) =>
            {
                SyncVirtualScreenBounds();
                if (_climbWindows) _scanner.Refresh(Handle);
                if (!TopMost) TopMost = true;
            };
            _windowScanTimer.Start();

            _tickTimer = new Timer { Interval = 16 }; // ~60 FPS
            _tickTimer.Tick += (s, e) => UpdateAndRender(0.016f);
            _tickTimer.Start();

            GetCursorPos(out _lastCursor);
            _scanner.Refresh(Handle);
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                // True non-intrusive click-through overlay that NEVER steals focus or blocks Alt+Tab!
                cp.ExStyle |= WS_EX_TOOLWINDOW | WS_EX_LAYERED | WS_EX_TRANSPARENT | WS_EX_NOACTIVATE;
                return cp;
            }
        }

        protected override void WndProc(ref Message m)
        {
            // Never steal focus from the user's active app/game when interacting with the fox
            if (m.Msg == WM_MOUSEACTIVATE)
            {
                m.Result = (IntPtr)MA_NOACTIVATE;
                return;
            }
            base.WndProc(ref m);
        }

        private void SyncVirtualScreenBounds()
        {
            Rectangle vs = SystemInformation.VirtualScreen;
            if (vs != _virtualBounds)
            {
                _virtualBounds = vs;
                Bounds = vs;
            }
        }

        // Dynamic OS-level click-through: 100% pass-through everywhere EXCEPT directly over the fox!
        private void SetClickThrough(bool passThrough)
        {
            if (passThrough == _clickThroughActive || !IsHandleCreated) return;
            _clickThroughActive = passThrough;
            int ex = GetWindowLong(Handle, GWL_EXSTYLE);
            if (passThrough) ex |= WS_EX_TRANSPARENT;
            else ex &= ~WS_EX_TRANSPARENT;
            SetWindowLong(Handle, GWL_EXSTYLE, ex);
        }

        private ContextMenuStrip BuildContextMenu()
        {
            ContextMenuStrip m = new ContextMenuStrip();
            m.Items.Add("Sev ♥", null, (s, e) => TriggerPet());
            m.Items.Add("Çilek At (Mama Ver)", null, (s, e) => SpawnBerry(null));
            m.Items.Add("Kelebek Sal", null, (s, e) => SpawnButterfly());
            m.Items.Add("Pencereye Zıpla", null, (s, e) => TryJumpToWindow(true));
            m.Items.Add("Diğer Ekrana Geç", null, (s, e) => JumpToOtherMonitor());
            m.Items.Add("Saklan / Geri Çağır", null, (s, e) => ToggleHide());
            m.Items.Add("Uyu / Uyandır", null, (s, e) => ToggleSleep());
            m.Items.Add(new ToolStripSeparator());

            _miClimb = new ToolStripMenuItem("Pencerelere Tırman") { Checked = true, CheckOnClick = true };
            _miClimb.CheckedChanged += (s, e) => _climbWindows = _miClimb.Checked;
            m.Items.Add(_miClimb);

            _miSantaHat = new ToolStripMenuItem("Noel Şapkası") { Checked = true, CheckOnClick = true };
            _miSantaHat.CheckedChanged += (s, e) => _santaHatEnabled = _miSantaHat.Checked;
            m.Items.Add(_miSantaHat);

            _miSound = new ToolStripMenuItem("8-Bit Sesler") { Checked = true, CheckOnClick = true };
            _miSound.CheckedChanged += (s, e) => RetroAudio.Enabled = _miSound.Checked;
            m.Items.Add(_miSound);

            ToolStripMenuItem sizeMenu = new ToolStripMenuItem("Tilki Boyutu");
            sizeMenu.DropDownItems.Add("Küçük (2x)", null, (s, e) => SetScale(2));
            sizeMenu.DropDownItems.Add("Orta (3x)", null, (s, e) => SetScale(3));
            sizeMenu.DropDownItems.Add("Büyük (4x)", null, (s, e) => SetScale(4));
            m.Items.Add(sizeMenu);

            m.Items.Add(new ToolStripSeparator());
            m.Items.Add("Çıkış", null, (s, e) => Close());
            return m;
        }

        private void SetScale(int nextScale)
        {
            float bottom = _y + FoxH;
            _pixelScale = nextScale;
            _y = bottom - FoxH;
        }

        private RectangleF FoxWorldRect
        {
            get { return new RectangleF(_x + FoxW * 0.08f, _y + FoxH * 0.08f, FoxW * 0.84f, FoxH * 0.88f); }
        }

        private Screen GetMonitorAt(float worldX, float worldY)
        {
            Screen[] screens = Screen.AllScreens;
            for (int i = 0; i < screens.Length; i++)
            {
                if (screens[i].Bounds.Contains((int)worldX, (int)worldY))
                    return screens[i];
            }
            // Closest horizontal monitor fallback
            Screen best = Screen.PrimaryScreen;
            float bestDist = float.MaxValue;
            for (int i = 0; i < screens.Length; i++)
            {
                float cx = screens[i].Bounds.Left + screens[i].Bounds.Width * 0.5f;
                float d = Math.Abs(cx - worldX);
                if (d < bestDist) { bestDist = d; best = screens[i]; }
            }
            return best;
        }

        private void JumpToOtherMonitor()
        {
            Screen[] screens = Screen.AllScreens;
            if (screens.Length < 2)
            {
                TryJumpToWindow(true);
                return;
            }
            Screen cur = GetMonitorAt(_x + FoxW * 0.5f, _y + FoxH * 0.5f);
            Screen next = screens[0];
            for (int i = 0; i < screens.Length; i++)
            {
                if (screens[i].DeviceName != cur.DeviceName)
                {
                    next = screens[i];
                    break;
                }
            }
            Rectangle w = next.WorkingArea;
            _x = w.Left + w.Width * 0.45f;
            _y = w.Top + 40;
            _vx = _rng.Next(-120, 121);
            _vy = -120f;
            _fallStartY = _y;
            _fallTracking = true;
            _state = FoxState.Fall;
            _currentWindowHandle = IntPtr.Zero;
            _currentSurfaceApp = AppKind.Other;
            RetroAudio.PlayJump();
            SpawnExclaim();
        }

        private void OnFoxMouseDown(object sender, MouseEventArgs e)
        {
            Point worldPt = new Point(e.X + _virtualBounds.Left, e.Y + _virtualBounds.Top);
            if (e.Button == MouseButtons.Left)
            {
                if (_state == FoxState.Peeking)
                {
                    CallFoxBack();
                    return;
                }
                if (FoxWorldRect.Contains(worldPt))
                {
                    _dragging = true;
                    _dragOffset = new Point(worldPt.X - (int)_x, worldPt.Y - (int)_y);
                    _state = FoxState.Carried;
                    _currentWindowHandle = IntPtr.Zero;
                    _currentSurfaceApp = AppKind.Other;
                    _vx = 0;
                    _vy = 0;
                    RetroAudio.PlayPickup();
                }
            }
        }

        private void OnFoxMouseMove(object sender, MouseEventArgs e)
        {
            if (_dragging)
            {
                Point worldPt = new Point(e.X + _virtualBounds.Left, e.Y + _virtualBounds.Top);
                float nx = worldPt.X - _dragOffset.X;
                float ny = worldPt.Y - _dragOffset.Y;
                _vx = (nx - _x) * 18f;
                _vy = (ny - _y) * 18f;
                if (Math.Abs(_vx) > 20f) _facingRight = _vx > 0;
                _x = nx;
                _y = ny;
            }
        }

        private void OnFoxMouseUp(object sender, MouseEventArgs e)
        {
            if (!_dragging) return;
            _dragging = false;

            float floor = FindSurfaceBelow(_x + FoxW * 0.5f, _y + FoxH, out _currentSurfaceApp, out _currentWindowHandle);
            if (Math.Abs(_vx) < 42f && Math.Abs(_vy) < 42f && _y >= floor - FoxH - 12f)
            {
                TriggerPet();
                return;
            }

            _vx = Math.Max(-520f, Math.Min(520f, _vx));
            _vy = Math.Max(-480f, Math.Min(260f, _vy));
            _fallStartY = _y;
            _fallTracking = true;
            _state = FoxState.Fall;
        }

        private void TriggerPet()
        {
            if (_state == FoxState.Hidden) CallFoxBack();
            _recentPetCount++;
            _recentPetResetTimer = 5.5f;

            // Rapidly petting 3+ times triggers joyful zoomies + heart shower!
            if (_recentPetCount >= 3)
            {
                _recentPetCount = 0;
                _state = FoxState.Run;
                _stateTimer = 2.8f;
                _facingRight = _rng.Next(2) == 0;
                _vx = _facingRight ? 295f : -295f;
                RetroAudio.PlayHappy();
                for (int i = 0; i < 6; i++)
                {
                    SpawnParticle(
                        _x + FoxW * (0.15f + i * 0.14f),
                        _y + 2,
                        _rng.Next(-35, 36),
                        -55f - _rng.Next(30),
                        FoxSprites.GetProp("heart", FoxSprites.HeartSprite),
                        1.15f + (float)_rng.NextDouble() * 0.35f,
                        Math.Max(2, _pixelScale));
                }
                return;
            }

            _state = FoxState.Happy;
            _stateTimer = 2.0f;
            _vx = 0;
            RetroAudio.PlayHappy();
            for (int i = 0; i < 3; i++)
            {
                SpawnParticle(
                    _x + FoxW * (0.28f + i * 0.22f),
                    _y + 4,
                    _rng.Next(-18, 19),
                    -45f - _rng.Next(24),
                    FoxSprites.GetProp("heart", FoxSprites.HeartSprite),
                    1.1f + (float)_rng.NextDouble() * 0.35f,
                    Math.Max(2, _pixelScale));
            }
        }

        private void SpawnBerry(Point? pos)
        {
            if (_state == FoxState.Hidden) CallFoxBack();
            Screen mon = GetMonitorAt(_x + FoxW * 0.5f, _y + FoxH * 0.5f);
            Rectangle wa = mon.WorkingArea;
            int bx = pos.HasValue ? pos.Value.X : _rng.Next(wa.Left + 80, Math.Max(wa.Left + 120, wa.Right - 80));
            int by = pos.HasValue ? pos.Value.Y : wa.Top + 70;
            _berry = new BerryItem { X = bx, Y = by, Vx = _rng.Next(-45, 46), Vy = -50f, OnGround = false };
            _state = FoxState.ChaseBerry;
            _stateTimer = 14f;
            SpawnExclaim();
        }

        private void SpawnButterfly()
        {
            if (_state == FoxState.Hidden) CallFoxBack();
            Screen mon = GetMonitorAt(_x + FoxW * 0.5f, _y + FoxH * 0.5f);
            Rectangle wa = mon.WorkingArea;
            bool fromLeft = _rng.Next(2) == 0;
            float startX = fromLeft ? wa.Left + 24 : wa.Right - 48;
            float startY = wa.Bottom - FoxH * 2.1f - _rng.Next(60, 210);
            _butterfly = new ButterflyItem
            {
                X = startX,
                Y = startY,
                BaseY = startY,
                SpeedX = fromLeft ? 112f : -112f,
                Phase = (float)(_rng.NextDouble() * Math.PI * 2),
                Life = 15f
            };
            _state = FoxState.ChaseButterfly;
            _stateTimer = 15f;
            SpawnExclaim();
        }

        private void ToggleHide()
        {
            if (_state == FoxState.Hidden || _state == FoxState.Peeking) CallFoxBack();
            else StartGoingToHide();
        }

        private void StartGoingToHide()
        {
            float mid = _virtualBounds.Left + _virtualBounds.Width * 0.5f;
            _hideSide = (_x + FoxW * 0.5f < mid) ? -1 : 1;
            _facingRight = _hideSide > 0;
            _state = FoxState.GoingToHide;
            _stateTimer = 9f;
        }

        private void CallFoxBack()
        {
            if (_state == FoxState.Hidden || _state == FoxState.Peeking)
            {
                Screen[] screens = Screen.AllScreens;
                Screen targetMon = screens[_rng.Next(screens.Length)];
                Rectangle wa = targetMon.WorkingArea;
                bool onLeft = _hideSide < 0;
                _x = onLeft ? wa.Left - FoxW * 0.35f : wa.Right - FoxW * 0.65f;
                _y = wa.Bottom - FoxH;
                _facingRight = onLeft;
                _vx = onLeft ? 165f : -165f;
                _state = FoxState.Run;
                _stateTimer = 2.4f;
                RetroAudio.PlayPeek();
            }
            else
            {
                TriggerPet();
            }
        }

        private void ToggleSleep()
        {
            if (_state == FoxState.Sleep)
            {
                _state = FoxState.Stretch;
                _stateTimer = 1.6f;
                RetroAudio.PlayStretch();
            }
            else
            {
                if (_state == FoxState.Hidden) CallFoxBack();
                _state = FoxState.Sleep;
                _stateTimer = 18f;
                _vx = 0;
            }
        }

        private void StartFalling(bool startled)
        {
            _fallStartY = _y;
            _fallTracking = true;
            _currentWindowHandle = IntPtr.Zero;
            if (startled)
            {
                _state = FoxState.Startled;
                _stateTimer = 0.22f;
                _vy = -130f;
                _vx = _facingRight ? -40f : 40f;
                SpawnExclaim();
                SpawnSweatDrop();
                RetroAudio.PlayStartle();
            }
            else
            {
                _state = FoxState.Fall;
                _vy = 0f;
            }
        }

        private bool TryJumpToWindow(bool forced)
        {
            if (!_climbWindows || _scanner.Platforms.Count == 0) return false;
            float foxCenterX = _x + FoxW * 0.5f;
            float foxBottom = _y + FoxH;

            List<WindowPlatform> candidates = new List<WindowPlatform>();
            foreach (WindowPlatform p in _scanner.Platforms)
            {
                if (p.Handle == _currentWindowHandle) continue;
                float dy = foxBottom - p.Top;
                float dx = Math.Abs(((p.Left + p.Right) * 0.5f) - foxCenterX);
                if (dy > 20f && dy < 580f && dx < 900f && (p.Right - p.Left) >= FoxW * 1.4f)
                {
                    // Prioritize foreground or interactive apps (Code, Music, Chat, Browser)!
                    candidates.Add(p);
                    if (p.IsForeground || p.Kind == AppKind.Code || p.Kind == AppKind.Music || p.Kind == AppKind.Chat)
                        candidates.Add(p);
                }
            }
            if (candidates.Count == 0 && forced)
            {
                candidates.AddRange(_scanner.Platforms);
            }
            if (candidates.Count == 0) return false;

            WindowPlatform pick = candidates[_rng.Next(candidates.Count)];
            float landX = Math.Max(pick.Left + 8, Math.Min(pick.Right - FoxW - 8, foxCenterX - FoxW * 0.5f));
            if (Math.Abs(landX - _x) > 420f)
            {
                landX = pick.Left + (pick.Right - pick.Left) * 0.5f - FoxW * 0.5f;
            }

            float targetY = pick.Top - FoxH;
            _facingRight = landX >= _x;

            float heightDiff = Math.Max(45f, (_y - targetY) + 80f);
            _vy = -(float)Math.Sqrt(2f * 1280f * heightDiff);
            float airTime = Math.Max(0.45f, (-_vy * 1.55f) / 1280f);
            _vx = Math.Max(-480f, Math.Min(480f, (landX - _x) / airTime));
            _state = FoxState.Jump;
            _fallTracking = false;
            RetroAudio.PlayJump();
            SpawnDust(_x + FoxW * 0.5f, _y + FoxH - 6);
            return true;
        }

        private float FindSurfaceBelow(float worldCenterX, float worldFeetY, out AppKind surfaceApp, out IntPtr winHandle)
        {
            Screen mon = GetMonitorAt(worldCenterX, worldFeetY);
            float bestY = mon.WorkingArea.Bottom;
            surfaceApp = AppKind.Other;
            winHandle = IntPtr.Zero;

            if (_climbWindows)
            {
                foreach (WindowPlatform p in _scanner.Platforms)
                {
                    if (worldCenterX >= p.Left && worldCenterX <= p.Right)
                    {
                        if (p.Top >= worldFeetY - 16f && p.Top < bestY)
                        {
                            bestY = p.Top;
                            surfaceApp = p.Kind;
                            winHandle = p.Handle;
                        }
                    }
                }
            }
            return bestY;
        }

        private void SpawnParticle(float x, float y, float vx, float vy, Bitmap sprite, float life, int scale)
        {
            if (_particles.Count > 36) _particles.RemoveAt(0);
            _particles.Add(new Particle
            {
                X = x,
                Y = y,
                Vx = vx,
                Vy = vy,
                Sprite = sprite,
                Life = life,
                MaxLife = life,
                Scale = scale
            });
        }

        private void SpawnDust(float x, float y)
        {
            SpawnParticle(x - 10, y - 10, -25, -18, FoxSprites.GetProp("dust", FoxSprites.DustSprite), 0.42f, Math.Max(2, _pixelScale));
            SpawnParticle(x + 4, y - 10, 25, -18, FoxSprites.GetProp("dust", FoxSprites.DustSprite), 0.42f, Math.Max(2, _pixelScale));
        }

        private void SpawnExclaim()
        {
            SpawnParticle(_x + FoxW * 0.46f, _y - 12, 0, -22, FoxSprites.GetProp("exclaim", FoxSprites.ExclaimSprite), 0.72f, Math.Max(2, _pixelScale));
        }

        private void SpawnSweatDrop()
        {
            float sx = _x + FoxW * (_facingRight ? 0.34f : 0.62f);
            SpawnParticle(sx, _y + 4, _facingRight ? -18 : 18, -28, FoxSprites.GetProp("sweat", FoxSprites.SweatDropSprite), 0.75f, Math.Max(2, _pixelScale));
        }

        private void UpdateCursorAndClickThrough(float dt)
        {
            Point cur;
            GetCursorPos(out cur);

            // CRITICAL: Only allow mouse hits when cursor is directly over the fox (or dragging or menu open)!
            // Everywhere else is 100% OS click-through so your work is NEVER interrupted!
            bool cursorOverFox = (_state != FoxState.Hidden) && FoxWorldRect.Contains(cur);
            bool menuOpen = _menu != null && _menu.Visible;
            SetClickThrough(!(cursorOverFox || _dragging || menuOpen));

            float moveDist = (float)Math.Sqrt((cur.X - _lastCursor.X) * (cur.X - _lastCursor.X) + (cur.Y - _lastCursor.Y) * (cur.Y - _lastCursor.Y));
            _lastCursor = cur;

            if (moveDist < 2f)
            {
                _cursorIdleSeconds += dt;
                _cursorShakeEnergy = Math.Max(0f, _cursorShakeEnergy - dt * 1200f);
            }
            else
            {
                _cursorIdleSeconds = 0f;
                _cursorShakeEnergy = Math.Min(2400f, _cursorShakeEnergy + moveDist);
            }

            if (_petCooldown > 0f) _petCooldown -= dt;
            if (_recentPetResetTimer > 0f)
            {
                _recentPetResetTimer -= dt;
                if (_recentPetResetTimer <= 0f) _recentPetCount = 0;
            }

            if (_state != FoxState.Hidden && _state != FoxState.Carried && _state != FoxState.Jump && _state != FoxState.Fall && _state != FoxState.Dizzy)
            {
                // Gentle mouse rub over the fox = petting!
                if (cursorOverFox && moveDist > 2f && moveDist < 42f && _petCooldown <= 0f)
                {
                    _petRubDistance += moveDist;
                    if (_petRubDistance > 115f)
                    {
                        _petRubDistance = 0f;
                        _petCooldown = 3.2f;
                        TriggerPet();
                    }
                }
                else if (!cursorOverFox)
                {
                    _petRubDistance = Math.Max(0f, _petRubDistance - dt * 60f);
                }

                // Rapid mouse shake next to fox -> startled wide-eyed leap!
                float distToFox = (float)Math.Sqrt((cur.X - (_x + FoxW * 0.5f)) * (cur.X - (_x + FoxW * 0.5f)) +
                                                   (cur.Y - (_y + FoxH * 0.5f)) * (cur.Y - (_y + FoxH * 0.5f)));
                if (distToFox < FoxW * 1.15f && _cursorShakeEnergy > 1000f && _state != FoxState.Run && _state != FoxState.Startled)
                {
                    _cursorShakeEnergy = 0f;
                    _facingRight = (_x + FoxW * 0.5f) >= cur.X;
                    _vx = _facingRight ? 245f : -245f;
                    _vy = -225f;
                    _fallTracking = false;
                    _state = FoxState.Startled;
                    _stateTimer = 0.42f;
                    SpawnExclaim();
                    SpawnSweatDrop();
                    RetroAudio.PlayStartle();
                }

                // Idle cursor for 14s on same monitor -> curious fox trots over to sit beside cursor!
                if (_cursorIdleSeconds > 14f && _cursorIdleSeconds < 14.1f &&
                    (_state == FoxState.Idle || _state == FoxState.Walk || _state == FoxState.Sit))
                {
                    if (Math.Abs(cur.Y - (_y + FoxH * 0.6f)) < 180f)
                    {
                        _state = FoxState.ChaseCursor;
                        _stateTimer = 5f;
                    }
                }
            }
        }

        private void PickNextAutonomousAction()
        {
            int hour = DateTime.Now.Hour;
            bool isNight = hour >= 0 && hour < 6;

            if (_berry != null) { _state = FoxState.ChaseBerry; _stateTimer = 12f; return; }
            if (_butterfly != null) { _state = FoxState.ChaseButterfly; _stateTimer = 12f; return; }

            // If perched on a real open app window, interact visually with it!
            if (_currentWindowHandle != IntPtr.Zero && _rng.Next(100) < 42)
            {
                if (_currentSurfaceApp == AppKind.Code || _currentSurfaceApp == AppKind.Music ||
                    _currentSurfaceApp == AppKind.Chat || _currentSurfaceApp == AppKind.Game)
                {
                    _state = FoxState.AppInteract;
                    _stateTimer = _rng.Next(5, 10);
                    _vx = 0;
                    return;
                }
                else
                {
                    // Peek curiously DOWN over the top of the browser/window!
                    _state = FoxState.WindowPeek;
                    _stateTimer = _rng.Next(3, 6);
                    _vx = 0;
                    return;
                }
            }

            int roll = _rng.Next(100);
            if (_scanner.MediaAppDetected && roll < 16)
            {
                _currentSurfaceApp = AppKind.Music;
                _state = FoxState.AppInteract;
                _stateTimer = _rng.Next(6, 11);
                _vx = 0;
            }
            else if (isNight && roll < 24)
            {
                _state = FoxState.Sleep;
                _stateTimer = _rng.Next(10, 22);
                _vx = 0;
            }
            else if (roll < 38)
            {
                // Walk freely across ALL monitors!
                _facingRight = _rng.Next(2) == 0;
                if (_x < _virtualBounds.Left + 140) _facingRight = true;
                if (_x > _virtualBounds.Right - FoxW - 140) _facingRight = false;
                _vx = _facingRight ? _rng.Next(80, 125) : -_rng.Next(80, 125);
                _state = FoxState.Walk;
                _stateTimer = _rng.Next(4, 9);
            }
            else if (roll < 52)
            {
                // Playful zoomies (can cross from Monitor 1 into Monitor 2!)
                _facingRight = _rng.Next(2) == 0;
                if (_x < _virtualBounds.Left + 200) _facingRight = true;
                if (_x > _virtualBounds.Right - FoxW - 200) _facingRight = false;
                _vx = _facingRight ? _rng.Next(215, 290) : -_rng.Next(215, 290);
                _state = FoxState.Run;
                _stateTimer = _rng.Next(2, 5);
                SpawnDust(_x + FoxW * 0.5f, _y + FoxH - 4);
            }
            else if (roll < 68 && TryJumpToWindow(false))
            {
                // Jumped onto an open window on Monitor 1 or Monitor 2!
            }
            else if (roll < 78)
            {
                // Wander off monitor edge and hide for a bit, then peek back!
                StartGoingToHide();
            }
            else if (roll < 85)
            {
                SpawnButterfly();
            }
            else if (roll < 90)
            {
                // Cute sudden fox sneeze!
                _state = FoxState.Sneeze;
                _stateTimer = 1.0f;
                _sneezeFired = false;
                _vx = 0;
            }
            else if (roll < 95)
            {
                // Cozy fox play-bow stretch!
                _state = FoxState.Stretch;
                _stateTimer = 1.9f;
                _vx = 0;
                RetroAudio.PlayStretch();
            }
            else if (roll < 98)
            {
                _state = FoxState.Sit;
                _stateTimer = _rng.Next(4, 8);
                _vx = 0;
            }
            else
            {
                _state = FoxState.Sleep;
                _stateTimer = _rng.Next(8, 16);
                _vx = 0;
            }
        }

        private void UpdateProps(float dt)
        {
            if (_berry != null && !_berry.OnGround)
            {
                _berry.Vy += 980f * dt;
                _berry.X += _berry.Vx * dt;
                _berry.Y += _berry.Vy * dt;
                _berry.X = Math.Max(_virtualBounds.Left + 24, Math.Min(_virtualBounds.Right - 48, _berry.X));

                int bSize = 8 * _pixelScale;
                AppKind dummyApp;
                IntPtr dummyH;
                float floorY = FindSurfaceBelow(_berry.X + bSize * 0.5f, _berry.Y + bSize, out dummyApp, out dummyH);
                if (_berry.Y + bSize >= floorY)
                {
                    _berry.Y = floorY - bSize;
                    _berry.Vy = 0;
                    _berry.Vx = 0;
                    _berry.OnGround = true;
                }
            }

            if (_butterfly != null)
            {
                _butterfly.Life -= dt;
                _butterfly.Phase += dt * 4.4f;
                _butterfly.X += _butterfly.SpeedX * dt;
                _butterfly.Y = _butterfly.BaseY + (float)Math.Sin(_butterfly.Phase) * 32f;

                if (_butterfly.X < _virtualBounds.Left + 30) _butterfly.SpeedX = Math.Abs(_butterfly.SpeedX);
                if (_butterfly.X > _virtualBounds.Right - 60) _butterfly.SpeedX = -Math.Abs(_butterfly.SpeedX);
                if (_butterfly.Life <= 0f) _butterfly = null;
            }

            for (int i = _particles.Count - 1; i >= 0; i--)
            {
                Particle p = _particles[i];
                p.Life -= dt;
                p.X += p.Vx * dt;
                p.Y += p.Vy * dt;
                if (p.Life <= 0f) _particles.RemoveAt(i);
            }
        }

        private void UpdateAndRender(float dt)
        {
            _animTime += dt;
            _blinkTimer -= dt;
            if (_blinkTimer < -0.14f) _blinkTimer = 2.6f + (float)_rng.NextDouble() * 3.8f;

            UpdateCursorAndClickThrough(dt);
            UpdateProps(dt);

            if (_state != FoxState.Carried && _state != FoxState.Hidden && _state != FoxState.Peeking && _state != FoxState.GoingToHide)
            {
                _stateTimer -= dt;
            }

            AppKind surfApp;
            IntPtr surfWin;
            float floorY = FindSurfaceBelow(_x + FoxW * 0.5f, _y + FoxH, out surfApp, out surfWin);

            switch (_state)
            {
                case FoxState.Carried:
                    break;

                case FoxState.Startled:
                    _vy += 1280f * dt;
                    _x += _vx * dt;
                    _y += _vy * dt;
                    _x = Math.Max(_virtualBounds.Left, Math.Min(_virtualBounds.Right - FoxW, _x));
                    if (_stateTimer <= 0f)
                    {
                        if (!_fallTracking)
                        {
                            _fallStartY = _y;
                            _fallTracking = true;
                        }
                        _state = FoxState.Fall;
                    }
                    break;

                case FoxState.Jump:
                case FoxState.Fall:
                    _vy += 1280f * dt;
                    _x += _vx * dt;
                    _y += _vy * dt;
                    _x = Math.Max(_virtualBounds.Left, Math.Min(_virtualBounds.Right - FoxW, _x));
                    if (_vy > 0)
                    {
                        if (_state == FoxState.Jump || !_fallTracking)
                        {
                            _fallStartY = _y;
                            _fallTracking = true;
                        }
                        _state = FoxState.Fall;
                        AppKind landApp;
                        IntPtr landWin;
                        float landY = FindSurfaceBelow(_x + FoxW * 0.5f, _y + FoxH, out landApp, out landWin);
                        if (_y + FoxH >= landY)
                        {
                            float impactVy = _vy;
                            float dropDist = (landY - FoxH) - _fallStartY;
                            _y = landY - FoxH;
                            _vy = 0;
                            _vx = 0;
                            _fallTracking = false;
                            _currentSurfaceApp = landApp;
                            _currentWindowHandle = landWin;

                            // High fall reaction: comical dizzy stun with orbiting gold stars + double dust puff + bonk!
                            if (dropDist >= 175f || impactVy >= 620f)
                            {
                                SpawnDust(_x + FoxW * 0.35f, landY - 4);
                                SpawnDust(_x + FoxW * 0.65f, landY - 4);
                                RetroAudio.PlayBonk();
                                _state = FoxState.Dizzy;
                                _stateTimer = 2.65f;
                                break;
                            }

                            SpawnDust(_x + FoxW * 0.5f, landY - 4);
                            if (_berry != null) _state = FoxState.ChaseBerry;
                            else if (_butterfly != null) _state = FoxState.ChaseButterfly;
                            else if (landWin != IntPtr.Zero && landApp != AppKind.Other)
                            {
                                _state = FoxState.AppInteract;
                                _stateTimer = 5.5f;
                            }
                            else
                            {
                                _state = FoxState.Idle;
                                _stateTimer = 1.4f;
                            }
                        }
                    }
                    break;

                case FoxState.Dizzy:
                    if (floorY > _y + FoxH + 10f) { StartFalling(false); break; }
                    _y = floorY - FoxH;
                    if (_stateTimer <= 0f)
                    {
                        // Shake it off with a quick stretch/idle!
                        _state = FoxState.Idle;
                        _stateTimer = 1.4f;
                    }
                    break;

                case FoxState.Sneeze:
                    if (floorY > _y + FoxH + 10f) { StartFalling(true); break; }
                    _y = floorY - FoxH;
                    if (!_sneezeFired && _stateTimer <= 0.55f)
                    {
                        _sneezeFired = true;
                        RetroAudio.PlaySneeze();
                        float puffX = _x + FoxW * (_facingRight ? 0.82f : 0.12f);
                        float puffY = _y + FoxH * 0.48f;
                        SpawnParticle(puffX, puffY, _facingRight ? 75f : -75f, -18f, FoxSprites.GetProp("dust", FoxSprites.DustSprite), 0.52f, Math.Max(2, _pixelScale));
                        // Tiny recoil nudge backward!
                        _x += _facingRight ? -6f : 6f;
                    }
                    if (_stateTimer <= 0f) PickNextAutonomousAction();
                    break;

                case FoxState.Stretch:
                    if (floorY > _y + FoxH + 10f) { StartFalling(true); break; }
                    _y = floorY - FoxH;
                    if (_stateTimer <= 0f) PickNextAutonomousAction();
                    break;

                case FoxState.Walk:
                case FoxState.Run:
                    _x += _vx * dt;
                    if (_x <= _virtualBounds.Left + 4) { _x = _virtualBounds.Left + 4; _vx = Math.Abs(_vx); _facingRight = true; }
                    if (_x >= _virtualBounds.Right - FoxW - 4) { _x = _virtualBounds.Right - FoxW - 4; _vx = -Math.Abs(_vx); _facingRight = false; }

                    AppKind nextApp;
                    IntPtr nextWin;
                    float nextFloor = FindSurfaceBelow(_x + FoxW * 0.5f, _y + FoxH, out nextApp, out nextWin);
                    if (nextFloor > _y + FoxH + 10f)
                    {
                        // Walked off window edge (or crossed to lower monitor!) -> fall smoothly
                        bool offWin = (_currentWindowHandle != IntPtr.Zero && nextWin == IntPtr.Zero);
                        StartFalling(offWin);
                    }
                    else
                    {
                        _y = nextFloor - FoxH;
                        _currentSurfaceApp = nextApp;
                        _currentWindowHandle = nextWin;
                    }

                    if (_state == FoxState.Run && _rng.Next(100) < 12)
                    {
                        SpawnParticle(_x + (_facingRight ? 8 : FoxW - 18), _y + FoxH - 14, -_vx * 0.15f, -15, FoxSprites.GetProp("dust", FoxSprites.DustSprite), 0.35f, Math.Max(2, _pixelScale - 1));
                    }
                    if (_stateTimer <= 0f) PickNextAutonomousAction();
                    break;

                case FoxState.GoingToHide:
                    _x += _hideSide * 205f * dt;
                    _facingRight = _hideSide > 0;
                    AppKind ha; IntPtr hw;
                    float hideFloor = FindSurfaceBelow(_x + FoxW * 0.5f, _y + FoxH, out ha, out hw);
                    if (hideFloor > _y + FoxH + 8f) _y = Math.Min(hideFloor - FoxH, _y + 380f * dt);
                    else _y = hideFloor - FoxH;

                    if ((_hideSide < 0 && _x + FoxW < _virtualBounds.Left - 14) ||
                        (_hideSide > 0 && _x > _virtualBounds.Right + 14))
                    {
                        _state = FoxState.Hidden;
                        _stateTimer = _rng.Next(6, 15);
                    }
                    break;

                case FoxState.Hidden:
                    _stateTimer -= dt;
                    if (_stateTimer <= 0f)
                    {
                        // Peek back in on EITHER Monitor 1 or Monitor 2!
                        Screen[] screens = Screen.AllScreens;
                        Screen mon = screens[_rng.Next(screens.Length)];
                        Rectangle mb = mon.Bounds;
                        Rectangle mw = mon.WorkingArea;
                        _hideSide = _rng.Next(2) == 0 ? -1 : 1;
                        _facingRight = _hideSide < 0;
                        _x = _hideSide < 0 ? mb.Left - FoxW * 0.28f : mb.Right - FoxW * 0.72f;
                        _y = mw.Bottom - FoxH - _rng.Next(0, 150);
                        _state = FoxState.Peeking;
                        _stateTimer = 2.6f;
                        RetroAudio.PlayPeek();
                    }
                    break;

                case FoxState.Peeking:
                    _stateTimer -= dt;
                    if (_stateTimer <= 0f)
                    {
                        bool fromLeft = _hideSide < 0;
                        _facingRight = fromLeft;
                        _vx = fromLeft ? 200f : -200f;
                        _vy = -260f;
                        _state = FoxState.Jump;
                        if (_rng.Next(100) < 35) SpawnButterfly();
                    }
                    break;

                case FoxState.ChaseCursor:
                    float dxCur = (_lastCursor.X - FoxW * 0.5f) - _x;
                    if (Math.Abs(dxCur) < 36f || _stateTimer <= 0f)
                    {
                        _vx = 0;
                        _state = FoxState.Sit;
                        _stateTimer = 4.2f;
                    }
                    else
                    {
                        _facingRight = dxCur > 0;
                        _vx = _facingRight ? 175f : -175f;
                        _x += _vx * dt;
                        AppKind ca; IntPtr cw;
                        float cf = FindSurfaceBelow(_x + FoxW * 0.5f, _y + FoxH, out ca, out cw);
                        if (cf > _y + FoxH + 10f) StartFalling(false);
                        else _y = cf - FoxH;
                    }
                    break;

                case FoxState.ChaseBerry:
                    if (_berry == null) { PickNextAutonomousAction(); break; }
                    float dxB = (_berry.X - FoxW * 0.45f) - _x;
                    float dyB = _berry.Y - (_y + FoxH * 0.6f);
                    if (Math.Abs(dxB) < 30f && Math.Abs(dyB) < 44f)
                    {
                        _berry = null;
                        _vx = 0;
                        _state = FoxState.Eat;
                        _stateTimer = 2.2f;
                        RetroAudio.PlayEat();
                    }
                    else
                    {
                        _facingRight = dxB > 0;
                        _vx = _facingRight ? 245f : -245f;
                        _x += _vx * dt;
                        AppKind ba; IntPtr bw;
                        float bf = FindSurfaceBelow(_x + FoxW * 0.5f, _y + FoxH, out ba, out bw);
                        if (bf > _y + FoxH + 10f) StartFalling(false);
                        else _y = bf - FoxH;

                        if (_berry.OnGround && dyB < -50f && Math.Abs(dxB) < 190f)
                        {
                            _vy = -(float)Math.Sqrt(2f * 1280f * Math.Min(440f, Math.Abs(dyB) + 90f));
                            _state = FoxState.Jump;
                            RetroAudio.PlayJump();
                        }
                    }
                    break;

                case FoxState.ChaseButterfly:
                    if (_butterfly == null) { PickNextAutonomousAction(); break; }
                    float dxF = (_butterfly.X - FoxW * 0.4f) - _x;
                    float dyF = _butterfly.Y - _y;
                    _facingRight = dxF > 0;
                    _vx = _facingRight ? 240f : -240f;
                    _x += _vx * dt;
                    AppKind fa; IntPtr fw;
                    float ff = FindSurfaceBelow(_x + FoxW * 0.5f, _y + FoxH, out fa, out fw);
                    if (ff > _y + FoxH + 10f) StartFalling(false);
                    else _y = ff - FoxH;

                    if (Math.Abs(dxF) < 78f && dyF < -30f && dyF > -280f && _rng.Next(100) < 14)
                    {
                        _vy = -440f;
                        _state = FoxState.Jump;
                        RetroAudio.PlayJump();
                    }
                    if (Math.Abs(dxF) < 36f && Math.Abs(dyF) < 44f)
                    {
                        _butterfly = null;
                        TriggerPet();
                    }
                    break;

                case FoxState.Eat:
                    _particleTimer += dt;
                    if (_particleTimer > 0.55f)
                    {
                        _particleTimer = 0f;
                        SpawnParticle(_x + FoxW * 0.5f, _y + 4, _rng.Next(-14, 15), -38, FoxSprites.GetProp("heart", FoxSprites.HeartSprite), 0.9f, Math.Max(2, _pixelScale));
                    }
                    if (_stateTimer <= 0f) PickNextAutonomousAction();
                    break;

                case FoxState.Sleep:
                    if (floorY > _y + FoxH + 10f) { StartFalling(true); break; }
                    _y = floorY - FoxH;
                    _particleTimer += dt;
                    if (_particleTimer > 1.25f)
                    {
                        _particleTimer = 0f;
                        SpawnParticle(_x + FoxW * (_facingRight ? 0.72f : 0.18f), _y + FoxH * 0.25f, 10, -26, FoxSprites.GetProp("zzz", FoxSprites.SleepZSprite), 1.4f, Math.Max(2, _pixelScale));
                    }
                    if (_stateTimer <= 0f)
                    {
                        // Wake up with a cozy fox stretch!
                        _state = FoxState.Stretch;
                        _stateTimer = 1.8f;
                        RetroAudio.PlayStretch();
                    }
                    break;

                case FoxState.AppInteract:
                    if (floorY > _y + FoxH + 10f) { StartFalling(true); break; }
                    _y = floorY - FoxH;
                    _particleTimer += dt;
                    if (_particleTimer > 0.95f)
                    {
                        _particleTimer = 0f;
                        Bitmap prop = FoxSprites.GetProp("music", FoxSprites.MusicNoteSprite);
                        if (_currentSurfaceApp == AppKind.Code) prop = FoxSprites.GetProp("code", FoxSprites.CodeTagSprite);
                        else if (_currentSurfaceApp == AppKind.Chat) prop = FoxSprites.GetProp("chat", FoxSprites.ChatBubbleSprite);
                        else if (_currentSurfaceApp == AppKind.Game) prop = FoxSprites.GetProp("spark", FoxSprites.GameSparkSprite);
                        SpawnParticle(_x + FoxW * 0.5f, _y - 4, _rng.Next(-16, 17), -34, prop, 1.2f, Math.Max(2, _pixelScale));
                    }
                    if (_stateTimer <= 0f) PickNextAutonomousAction();
                    break;

                case FoxState.WindowPeek:
                case FoxState.Idle:
                case FoxState.Sit:
                case FoxState.Happy:
                    if (floorY > _y + FoxH + 10f) { StartFalling(true); break; }
                    _y = floorY - FoxH;
                    if (_stateTimer <= 0f) PickNextAutonomousAction();
                    break;
            }

            Invalidate();
        }

        private FoxAnim ResolveCurrentFrame()
        {
            switch (_state)
            {
                case FoxState.Walk:
                case FoxState.ChaseCursor:
                    int wf = ((int)(_animTime * 9f)) % 4;
                    return wf == 0 ? FoxAnim.Walk1 : wf == 1 ? FoxAnim.Walk2 : wf == 2 ? FoxAnim.Walk3 : FoxAnim.Walk4;

                case FoxState.Run:
                case FoxState.GoingToHide:
                case FoxState.ChaseBerry:
                case FoxState.ChaseButterfly:
                    return ((int)(_animTime * 12f)) % 2 == 0 ? FoxAnim.Run1 : FoxAnim.Run2;

                case FoxState.Sit:
                    return ((int)(_animTime * 2.6f)) % 2 == 0 ? FoxAnim.Sit1 : FoxAnim.Sit2;

                case FoxState.AppInteract:
                    if (_currentSurfaceApp == AppKind.Code || _currentSurfaceApp == AppKind.Chat)
                        return FoxAnim.PeekDown;
                    return ((int)(_animTime * 5.2f)) % 2 == 0 ? FoxAnim.Sit1 : FoxAnim.Sit2;

                case FoxState.WindowPeek:
                    return FoxAnim.PeekDown;

                case FoxState.Sleep:
                    return ((int)(_animTime * 1.4f)) % 2 == 0 ? FoxAnim.Sleep1 : FoxAnim.Sleep2;

                case FoxState.Jump:
                    return FoxAnim.Jump;

                case FoxState.Fall:
                    return FoxAnim.Fall;

                case FoxState.Happy:
                    return ((int)(_animTime * 8f)) % 2 == 0 ? FoxAnim.Happy1 : FoxAnim.Happy2;

                case FoxState.Eat:
                    return ((int)(_animTime * 6f)) % 2 == 0 ? FoxAnim.Eat1 : FoxAnim.Eat2;

                case FoxState.Carried:
                    return FoxAnim.Carried;

                case FoxState.Peeking:
                    return FoxAnim.PeekSide;

                case FoxState.Dizzy:
                    return ((int)(_animTime * 6f)) % 2 == 0 ? FoxAnim.Dizzy1 : FoxAnim.Dizzy2;

                case FoxState.Startled:
                    return FoxAnim.Startled;

                case FoxState.Stretch:
                    return FoxAnim.Stretch;

                case FoxState.Sneeze:
                    return _stateTimer > 0.55f ? FoxAnim.Sneeze1 : FoxAnim.Sneeze2;

                default:
                    if (_blinkTimer < 0f) return FoxAnim.IdleBlink;
                    return ((int)(_animTime * 2.2f)) % 2 == 0 ? FoxAnim.Idle1 : FoxAnim.Idle2;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.SmoothingMode = SmoothingMode.None;
            g.Clear(ChromaKey);

            float ox = -_virtualBounds.Left;
            float oy = -_virtualBounds.Top;

            if (_berry != null)
            {
                Bitmap bBmp = FoxSprites.GetProp("berry", FoxSprites.BerrySprite);
                g.DrawImage(bBmp, _berry.X + ox, _berry.Y + oy, bBmp.Width * _pixelScale, bBmp.Height * _pixelScale);
            }

            if (_butterfly != null)
            {
                bool flap = ((int)(_animTime * 14f)) % 2 == 0;
                Bitmap fBmp = FoxSprites.GetProp(flap ? "bf1" : "bf2", flap ? FoxSprites.Butterfly1 : FoxSprites.Butterfly2);
                int fw = fBmp.Width * _pixelScale;
                int fh = fBmp.Height * _pixelScale;
                g.DrawImage(fBmp, _butterfly.X + ox, _butterfly.Y + oy, fw, fh);
            }

            if (_state != FoxState.Hidden)
            {
                FoxAnim anim = ResolveCurrentFrame();
                Bitmap foxBmp = FoxSprites.GetFox(anim, _facingRight);
                float drawX = _x + ox;
                float drawY = _y + oy + FootPad;
                g.DrawImage(foxBmp, drawX, drawY, FoxW, FoxH);

                // Draw cute pixel headphones when vibing to Spotify/YouTube!
                if (_state == FoxState.AppInteract && _currentSurfaceApp == AppKind.Music)
                {
                    Bitmap hp = FoxSprites.GetProp("hp", FoxSprites.HeadphonesOverlay);
                    Point ha = FoxSprites.GetHatAnchor(anim, _facingRight);
                    float hpX = drawX + (ha.X + 1) * _pixelScale;
                    float hpY = drawY + (ha.Y + 5) * _pixelScale;
                    g.DrawImage(hp, hpX, hpY, hp.Width * _pixelScale, hp.Height * _pixelScale);
                }

                // Draw cozy Santa Hat (Noel Şapkası) aligned precisely to each animation's head!
                if (_santaHatEnabled)
                {
                    Bitmap hat = FoxSprites.GetProp("santa_hat", FoxSprites.SantaHatOverlay, !_facingRight);
                    Point ha = FoxSprites.GetHatAnchor(anim, _facingRight);
                    float hatX = drawX + ha.X * _pixelScale;
                    float hatY = drawY + ha.Y * _pixelScale;
                    g.DrawImage(hat, hatX, hatY, hat.Width * _pixelScale, hat.Height * _pixelScale);
                }

                // Orbiting golden dizzy stars after landing from a high fall!
                if (_state == FoxState.Dizzy)
                {
                    Bitmap star = FoxSprites.GetProp("dizzy_star", FoxSprites.DizzyStarSprite);
                    int starSize = star.Width * Math.Max(2, _pixelScale - 1);
                    float cx = drawX + FoxW * (_facingRight ? 0.52f : 0.48f) - starSize * 0.5f;
                    float cy = drawY + FoxH * 0.12f;
                    for (int s = 0; s < 3; s++)
                    {
                        double ang = _animTime * 5.2 + s * (Math.PI * 2.0 / 3.0);
                        float sx = cx + (float)Math.Cos(ang) * (FoxW * 0.24f);
                        float sy = cy + (float)Math.Sin(ang) * (FoxH * 0.08f);
                        g.DrawImage(star, sx, sy, starSize, starSize);
                    }
                }
            }

            for (int i = 0; i < _particles.Count; i++)
            {
                Particle p = _particles[i];
                g.DrawImage(p.Sprite, p.X + ox, p.Y + oy, p.Sprite.Width * p.Scale, p.Sprite.Height * p.Scale);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _tickTimer.Stop();
            _windowScanTimer.Stop();
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
            base.OnFormClosing(e);
        }
    }
}
