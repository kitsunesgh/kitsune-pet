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
        ChaseCursor,
        ChaseButterfly,
        ChaseBerry,
        Vibing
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
        public bool FacingRight;
    }

    public sealed class KitsuneForm : Form
    {
        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out Point lpPoint);

        private static readonly Color ChromaKey = Color.FromArgb(255, 1, 2, 3);

        private readonly Timer _tickTimer;
        private readonly Timer _windowScanTimer;
        private readonly DesktopScanner _scanner = new DesktopScanner();
        private readonly Random _rng = new Random();
        private readonly NotifyIcon _trayIcon;
        private readonly ContextMenuStrip _menu;

        // Settings
        private int _pixelScale = 4; // 24 * 4 = 96px default
        private bool _climbWindows = true;
        private ToolStripMenuItem _miClimb;
        private ToolStripMenuItem _miSound;
        private ToolStripMenuItem _miHideToggle;

        // Fox Physics & State
        private FoxState _state = FoxState.Walk;
        private float _x, _y, _vx, _vy;
        private bool _facingRight = true;
        private float _stateTimer = 3.0f;
        private float _animTime = 0f;
        private float _blinkTimer = 3.5f;
        private float _particleTimer = 0f;
        private int _hideSide = 1; // -1 left edge, +1 right edge
        private float _targetX = 0f;
        private float _targetY = 0f;

        // Mouse Interaction Tracking
        private bool _dragging = false;
        private Point _dragOffset;
        private Point _lastCursor;
        private float _cursorIdleSeconds = 0f;
        private float _cursorShakeEnergy = 0f;
        private float _petRubDistance = 0f;
        private float _petCooldown = 0f;

        // Toys & Particles
        private readonly List<Particle> _particles = new List<Particle>();
        private BerryItem _berry = null;
        private ButterflyItem _butterfly = null;

        private int SpritePx { get { return 24 * _pixelScale; } }
        private Rectangle WorkArea { get { return Screen.PrimaryScreen.WorkingArea; } }
        private Rectangle FullBounds { get { return Screen.PrimaryScreen.Bounds; } }

        public KitsuneForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Bounds = FullBounds;
            TopMost = true;
            ShowInTaskbar = false;
            BackColor = ChromaKey;
            TransparencyKey = ChromaKey;
            DoubleBuffered = true;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);

            // Spawn fox gracefully on the taskbar
            _x = WorkArea.Width * 0.45f;
            _y = WorkArea.Bottom - SpritePx;
            _vx = 90f;
            _state = FoxState.Walk;
            _stateTimer = 4f;

            _menu = BuildContextMenu();
            ContextMenuStrip = _menu;

            _trayIcon = new NotifyIcon
            {
                Icon = FoxSprites.CreateTrayIcon(),
                Text = "Kitsune — Masaüstü Piksel Tilkin",
                ContextMenuStrip = _menu,
                Visible = true
            };
            _trayIcon.DoubleClick += (s, e) => CallFoxBack();

            MouseDown += OnFoxMouseDown;
            MouseMove += OnFoxMouseMove;
            MouseUp += OnFoxMouseUp;

            _windowScanTimer = new Timer { Interval = 350 };
            _windowScanTimer.Tick += (s, e) =>
            {
                if (_climbWindows) _scanner.Refresh(Handle);
                // Keep topmost smoothly without stealing focus
                if (!TopMost) TopMost = true;
            };
            _windowScanTimer.Start();

            _tickTimer = new Timer { Interval = 16 }; // ~60 FPS
            _tickTimer.Tick += (s, e) => UpdateAndRender(0.016f);
            _tickTimer.Start();

            GetCursorPos(out _lastCursor);
            _scanner.Refresh(Handle);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x80; // WS_EX_TOOLWINDOW (hide from Alt+Tab!)
                return cp;
            }
        }

        private ContextMenuStrip BuildContextMenu()
        {
            ContextMenuStrip m = new ContextMenuStrip();
            m.Items.Add("Sev ♥", null, (s, e) => TriggerPet());
            m.Items.Add("Çilek At (Mama Ver)", null, (s, e) => SpawnBerry(null));
            m.Items.Add("Kelebek Sal", null, (s, e) => SpawnButterfly());
            m.Items.Add("Pencereye Zıpla", null, (s, e) => TryJumpToWindow(true));
            _miHideToggle = new ToolStripMenuItem("Saklan / Geri Çağır", null, (s, e) => ToggleHide());
            m.Items.Add(_miHideToggle);
            m.Items.Add("Uyu / Uyandır", null, (s, e) => ToggleSleep());
            m.Items.Add(new ToolStripSeparator());

            _miClimb = new ToolStripMenuItem("Pencerelere Tırman") { Checked = true, CheckOnClick = true };
            _miClimb.CheckedChanged += (s, e) => _climbWindows = _miClimb.Checked;
            m.Items.Add(_miClimb);

            _miSound = new ToolStripMenuItem("8-Bit Sesler") { Checked = true, CheckOnClick = true };
            _miSound.CheckedChanged += (s, e) => RetroAudio.Enabled = _miSound.Checked;
            m.Items.Add(_miSound);

            ToolStripMenuItem sizeMenu = new ToolStripMenuItem("Tilki Boyutu");
            sizeMenu.DropDownItems.Add("Küçük (3x)", null, (s, e) => SetScale(3));
            sizeMenu.DropDownItems.Add("Orta (4x)", null, (s, e) => SetScale(4));
            sizeMenu.DropDownItems.Add("Büyük (5x)", null, (s, e) => SetScale(5));
            m.Items.Add(sizeMenu);

            m.Items.Add(new ToolStripSeparator());
            m.Items.Add("Çıkış", null, (s, e) => Close());
            return m;
        }

        private void SetScale(int nextScale)
        {
            float bottom = _y + SpritePx;
            _pixelScale = nextScale;
            _y = bottom - SpritePx;
        }

        private RectangleF FoxRect
        {
            get { return new RectangleF(_x, _y, SpritePx, SpritePx); }
        }

        private void OnFoxMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (_state == FoxState.Peeking)
                {
                    CallFoxBack();
                    return;
                }
                if (FoxRect.Contains(e.Location))
                {
                    _dragging = true;
                    _dragOffset = new Point(e.X - (int)_x, e.Y - (int)_y);
                    _state = FoxState.Carried;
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
                float nx = e.X - _dragOffset.X;
                float ny = e.Y - _dragOffset.Y;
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

            // Short click without real drag = Pet the fox!
            if (Math.Abs(_vx) < 40f && Math.Abs(_vy) < 40f && _y >= FindSurfaceBelow(_x + SpritePx * 0.5f, _y + SpritePx) - SpritePx - 12f)
            {
                TriggerPet();
                return;
            }

            // Otherwise gentle toss with gravity!
            _vx = Math.Max(-520f, Math.Min(520f, _vx));
            _vy = Math.Max(-520f, Math.Min(260f, _vy));
            _state = FoxState.Fall;
        }

        private void TriggerPet()
        {
            if (_state == FoxState.Hidden) CallFoxBack();
            _state = FoxState.Happy;
            _stateTimer = 2.1f;
            _vx = 0;
            RetroAudio.PlayHappy();
            for (int i = 0; i < 3; i++)
            {
                SpawnParticle(
                    _x + SpritePx * (0.28f + i * 0.22f),
                    _y + SpritePx * 0.12f,
                    (_rng.Next(-18, 19)),
                    -45f - _rng.Next(25),
                    FoxSprites.GetProp("heart", FoxSprites.HeartSprite),
                    1.1f + (float)_rng.NextDouble() * 0.4f,
                    Math.Max(2, _pixelScale - 1));
            }
        }

        private void SpawnBerry(Point? pos)
        {
            if (_state == FoxState.Hidden) CallFoxBack();
            int bx = pos.HasValue ? pos.Value.X : _rng.Next(WorkArea.Left + 90, Math.Max(WorkArea.Left + 120, WorkArea.Right - 90));
            int by = pos.HasValue ? pos.Value.Y : WorkArea.Top + 80;
            _berry = new BerryItem { X = bx, Y = by, Vx = _rng.Next(-40, 41), Vy = -60f, OnGround = false };
            _state = FoxState.ChaseBerry;
            _stateTimer = 14f;
            SpawnExclaim();
        }

        private void SpawnButterfly()
        {
            if (_state == FoxState.Hidden) CallFoxBack();
            bool fromLeft = _rng.Next(2) == 0;
            float startX = fromLeft ? WorkArea.Left + 24 : WorkArea.Right - 48;
            float startY = WorkArea.Bottom - SpritePx * 1.9f - _rng.Next(80, 220);
            _butterfly = new ButterflyItem
            {
                X = startX,
                Y = startY,
                BaseY = startY,
                SpeedX = fromLeft ? 105f : -105f,
                Phase = (float)(_rng.NextDouble() * Math.PI * 2),
                Life = 16f,
                FacingRight = fromLeft
            };
            _state = FoxState.ChaseButterfly;
            _stateTimer = 15f;
            SpawnExclaim();
        }

        private void ToggleHide()
        {
            if (_state == FoxState.Hidden || _state == FoxState.Peeking)
            {
                CallFoxBack();
            }
            else
            {
                StartGoingToHide();
            }
        }

        private void StartGoingToHide()
        {
            _hideSide = (_x + SpritePx * 0.5f < WorkArea.Width * 0.5f) ? -1 : 1;
            _facingRight = _hideSide > 0;
            _state = FoxState.GoingToHide;
            _stateTimer = 8f;
        }

        private void CallFoxBack()
        {
            if (_state == FoxState.Hidden || _state == FoxState.Peeking)
            {
                bool onLeft = _hideSide < 0;
                _x = onLeft ? WorkArea.Left - SpritePx * 0.4f : WorkArea.Right - SpritePx * 0.6f;
                _y = WorkArea.Bottom - SpritePx;
                _facingRight = onLeft;
                _vx = onLeft ? 150f : -150f;
                _state = FoxState.Run;
                _stateTimer = 2.2f;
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
                _state = FoxState.Idle;
                _stateTimer = 2f;
            }
            else
            {
                if (_state == FoxState.Hidden) CallFoxBack();
                _state = FoxState.Sleep;
                _stateTimer = 18f;
                _vx = 0;
            }
        }

        private bool TryJumpToWindow(bool forced)
        {
            if (!_climbWindows || _scanner.Platforms.Count == 0) return false;
            float foxCenterX = _x + SpritePx * 0.5f;
            float foxBottom = _y + SpritePx;

            List<WindowPlatform> candidates = new List<WindowPlatform>();
            foreach (WindowPlatform p in _scanner.Platforms)
            {
                // Prefer reachable platforms above or nearby
                float dy = foxBottom - p.Top;
                if (dy > 25f && dy < 540f && (p.Right - p.Left) >= SpritePx * 1.4f)
                {
                    candidates.Add(p);
                }
            }
            if (candidates.Count == 0 && forced)
            {
                candidates.AddRange(_scanner.Platforms);
            }
            if (candidates.Count == 0) return false;

            WindowPlatform pick = candidates[_rng.Next(candidates.Count)];
            float landX = Math.Max(pick.Left + 6, Math.Min(pick.Right - SpritePx - 6, foxCenterX - SpritePx * 0.5f));
            if (Math.Abs(landX - _x) > 360f)
            {
                landX = pick.Left + (pick.Right - pick.Left) * 0.5f - SpritePx * 0.5f;
            }

            _targetX = landX;
            _targetY = pick.Top - SpritePx;
            _facingRight = _targetX >= _x;

            float heightDiff = Math.Max(40f, (_y - _targetY) + 75f);
            _vy = -(float)Math.Sqrt(2f * 1280f * heightDiff);
            float airTime = Math.Max(0.45f, (-_vy * 1.55f) / 1280f);
            _vx = Math.Max(-420f, Math.Min(420f, (_targetX - _x) / airTime));
            _state = FoxState.Jump;
            RetroAudio.PlayJump();
            SpawnDust(_x + SpritePx * 0.5f, _y + SpritePx - 6);
            return true;
        }

        private float FindSurfaceBelow(float centerX, float feetY)
        {
            float bestY = WorkArea.Bottom;
            if (_climbWindows)
            {
                foreach (WindowPlatform p in _scanner.Platforms)
                {
                    if (centerX >= p.Left && centerX <= p.Right)
                    {
                        if (p.Top >= feetY - 14f && p.Top < bestY)
                        {
                            bestY = p.Top;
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
            SpawnParticle(x - 10, y - 10, -25, -18, FoxSprites.GetProp("dust", FoxSprites.DustSprite), 0.45f, Math.Max(2, _pixelScale - 1));
            SpawnParticle(x + 4, y - 10, 25, -18, FoxSprites.GetProp("dust", FoxSprites.DustSprite), 0.45f, Math.Max(2, _pixelScale - 1));
        }

        private void SpawnExclaim()
        {
            SpawnParticle(_x + SpritePx * 0.45f, _y - 16, 0, -22, FoxSprites.GetProp("exclaim", FoxSprites.ExclaimSprite), 0.75f, Math.Max(2, _pixelScale - 1));
        }

        private void UpdateCursorInteractions(float dt)
        {
            Point cur;
            GetCursorPos(out cur);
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

            if (_state != FoxState.Hidden && _state != FoxState.Carried && _state != FoxState.Jump && _state != FoxState.Fall)
            {
                // Gentle mouse rub over the fox = petting!
                if (FoxRect.Contains(cur) && moveDist > 2f && moveDist < 45f && _petCooldown <= 0f)
                {
                    _petRubDistance += moveDist;
                    if (_petRubDistance > 110f)
                    {
                        _petRubDistance = 0f;
                        _petCooldown = 3.2f;
                        TriggerPet();
                    }
                }
                else if (!FoxRect.Contains(cur))
                {
                    _petRubDistance = Math.Max(0f, _petRubDistance - dt * 60f);
                }

                // Rapid mouse shake right next to fox -> playful startled zoomie away!
                float distToFox = (float)Math.Sqrt((cur.X - (_x + SpritePx * 0.5f)) * (cur.X - (_x + SpritePx * 0.5f)) +
                                                   (cur.Y - (_y + SpritePx * 0.5f)) * (cur.Y - (_y + SpritePx * 0.5f)));
                if (distToFox < SpritePx * 1.4f && _cursorShakeEnergy > 950f && _state != FoxState.Run)
                {
                    _cursorShakeEnergy = 0f;
                    _facingRight = (_x + SpritePx * 0.5f) >= cur.X;
                    _vx = _facingRight ? 260f : -260f;
                    _vy = -210f;
                    _state = FoxState.Jump;
                    SpawnExclaim();
                    RetroAudio.PlayJump();
                }

                // Idle cursor for 14s -> curious fox trots over to sniff cursor!
                if (_cursorIdleSeconds > 14f && _cursorIdleSeconds < 14.1f &&
                    (_state == FoxState.Idle || _state == FoxState.Walk || _state == FoxState.Sit))
                {
                    if (Math.Abs(cur.Y - (_y + SpritePx * 0.6f)) < 160f)
                    {
                        _state = FoxState.ChaseCursor;
                        _stateTimer = 5f;
                    }
                }
            }
        }

        private void PickNextAutonomousAction()
        {
            // Keep track of night time for cozy naps
            int hour = DateTime.Now.Hour;
            bool isNight = hour >= 0 && hour < 6;

            int roll = _rng.Next(100);
            if (_berry != null)
            {
                _state = FoxState.ChaseBerry;
                _stateTimer = 12f;
                return;
            }
            if (_butterfly != null)
            {
                _state = FoxState.ChaseButterfly;
                _stateTimer = 12f;
                return;
            }

            if (isNight && roll < 22)
            {
                _state = FoxState.Sleep;
                _stateTimer = _rng.Next(10, 22);
                _vx = 0;
            }
            else if (_scanner.MediaAppDetected && roll < 20)
            {
                _state = FoxState.Vibing;
                _stateTimer = _rng.Next(6, 12);
                _vx = 0;
            }
            else if (roll < 36)
            {
                // Walk calmly
                _facingRight = _rng.Next(2) == 0;
                if (_x < WorkArea.Left + 120) _facingRight = true;
                if (_x > WorkArea.Right - SpritePx - 120) _facingRight = false;
                _vx = _facingRight ? _rng.Next(70, 115) : -_rng.Next(70, 115);
                _state = FoxState.Walk;
                _stateTimer = _rng.Next(3, 8);
            }
            else if (roll < 50)
            {
                // Playful zoomie run!
                _facingRight = _rng.Next(2) == 0;
                if (_x < WorkArea.Left + 180) _facingRight = true;
                if (_x > WorkArea.Right - SpritePx - 180) _facingRight = false;
                _vx = _facingRight ? _rng.Next(200, 270) : -_rng.Next(200, 270);
                _state = FoxState.Run;
                _stateTimer = _rng.Next(2, 5);
                SpawnDust(_x + SpritePx * 0.5f, _y + SpritePx - 4);
            }
            else if (roll < 64 && TryJumpToWindow(false))
            {
                // Jumped onto an open desktop window!
            }
            else if (roll < 75)
            {
                // Disappear off screen edge & come back later!
                StartGoingToHide();
            }
            else if (roll < 83)
            {
                // Spawn a wild butterfly and chase it!
                SpawnButterfly();
            }
            else if (roll < 92)
            {
                _state = FoxState.Sit;
                _stateTimer = _rng.Next(4, 9);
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
            // Berry physics
            if (_berry != null)
            {
                if (!_berry.OnGround)
                {
                    _berry.Vy += 980f * dt;
                    _berry.X += _berry.Vx * dt;
                    _berry.Y += _berry.Vy * dt;
                    _berry.X = Math.Max(WorkArea.Left + 24, Math.Min(WorkArea.Right - 48, _berry.X));

                    int bSize = 8 * _pixelScale;
                    float floorY = FindSurfaceBelow(_berry.X + bSize * 0.5f, _berry.Y + bSize);
                    if (_berry.Y + bSize >= floorY)
                    {
                        _berry.Y = floorY - bSize;
                        _berry.Vy = 0;
                        _berry.Vx = 0;
                        _berry.OnGround = true;
                    }
                }
            }

            // Butterfly flight
            if (_butterfly != null)
            {
                _butterfly.Life -= dt;
                _butterfly.Phase += dt * 4.2f;
                _butterfly.X += _butterfly.SpeedX * dt;
                _butterfly.Y = _butterfly.BaseY + (float)Math.Sin(_butterfly.Phase) * 34f;

                if (_butterfly.X < WorkArea.Left + 30) { _butterfly.SpeedX = Math.Abs(_butterfly.SpeedX); _butterfly.FacingRight = true; }
                if (_butterfly.X > WorkArea.Right - 60) { _butterfly.SpeedX = -Math.Abs(_butterfly.SpeedX); _butterfly.FacingRight = false; }

                if (_butterfly.Life <= 0f)
                {
                    _butterfly = null;
                }
            }

            // Particles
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

            UpdateCursorInteractions(dt);
            UpdateProps(dt);

            if (_state != FoxState.Carried && _state != FoxState.Hidden && _state != FoxState.Peeking && _state != FoxState.GoingToHide)
            {
                _stateTimer -= dt;
            }

            float centerX = _x + SpritePx * 0.5f;
            float feetY = _y + SpritePx;
            float floorY = FindSurfaceBelow(centerX, feetY);

            switch (_state)
            {
                case FoxState.Carried:
                    break;

                case FoxState.Jump:
                case FoxState.Fall:
                    _vy += 1280f * dt;
                    _x += _vx * dt;
                    _y += _vy * dt;
                    _x = Math.Max(WorkArea.Left, Math.Min(WorkArea.Right - SpritePx, _x));
                    if (_vy > 0)
                    {
                        _state = FoxState.Fall;
                        float landY = FindSurfaceBelow(_x + SpritePx * 0.5f, _y + SpritePx);
                        if (_y + SpritePx >= landY)
                        {
                            _y = landY - SpritePx;
                            _vy = 0;
                            _vx = 0;
                            SpawnDust(_x + SpritePx * 0.5f, landY - 4);
                            _state = _berry != null ? FoxState.ChaseBerry : (_butterfly != null ? FoxState.ChaseButterfly : FoxState.Idle);
                            _stateTimer = 1.4f;
                        }
                    }
                    break;

                case FoxState.Walk:
                case FoxState.Run:
                    _x += _vx * dt;
                    if (_x <= WorkArea.Left + 4) { _x = WorkArea.Left + 4; _vx = Math.Abs(_vx); _facingRight = true; }
                    if (_x >= WorkArea.Right - SpritePx - 4) { _x = WorkArea.Right - SpritePx - 4; _vx = -Math.Abs(_vx); _facingRight = false; }

                    // Check if fox walked off the edge of an open window -> gravity fall!
                    float nextFloor = FindSurfaceBelow(_x + SpritePx * 0.5f, _y + SpritePx);
                    if (nextFloor > _y + SpritePx + 8f)
                    {
                        _state = FoxState.Fall;
                        _vy = 0;
                    }
                    else
                    {
                        _y = nextFloor - SpritePx;
                    }

                    if (_state == FoxState.Run && _rng.Next(100) < 12)
                    {
                        SpawnParticle(_x + (_facingRight ? 6 : SpritePx - 16), _y + SpritePx - 14, -_vx * 0.15f, -15, FoxSprites.GetProp("dust", FoxSprites.DustSprite), 0.35f, Math.Max(2, _pixelScale - 2));
                    }
                    if (_stateTimer <= 0f) PickNextAutonomousAction();
                    break;

                case FoxState.GoingToHide:
                    float hideSpeed = 195f;
                    _x += _hideSide * hideSpeed * dt;
                    _facingRight = _hideSide > 0;
                    float hideFloor = FindSurfaceBelow(_x + SpritePx * 0.5f, _y + SpritePx);
                    if (hideFloor > _y + SpritePx + 8f) _y = Math.Min(hideFloor - SpritePx, _y + 380f * dt);
                    else _y = hideFloor - SpritePx;

                    if ((_hideSide < 0 && _x + SpritePx < FullBounds.Left - 12) ||
                        (_hideSide > 0 && _x > FullBounds.Right + 12))
                    {
                        _state = FoxState.Hidden;
                        _stateTimer = _rng.Next(6, 15); // Gone for 6-15 seconds!
                    }
                    break;

                case FoxState.Hidden:
                    _stateTimer -= dt;
                    if (_stateTimer <= 0f)
                    {
                        // Peek out curiously from the screen edge before returning!
                        _hideSide = _rng.Next(2) == 0 ? -1 : 1;
                        _facingRight = _hideSide < 0;
                        _x = _hideSide < 0 ? FullBounds.Left - SpritePx * 0.35f : FullBounds.Right - SpritePx * 0.65f;
                        _y = WorkArea.Bottom - SpritePx - _rng.Next(0, 140);
                        _state = FoxState.Peeking;
                        _stateTimer = 2.6f;
                        RetroAudio.PlayPeek();
                    }
                    break;

                case FoxState.Peeking:
                    _stateTimer -= dt;
                    if (_stateTimer <= 0f)
                    {
                        // Hop back onto the desktop!
                        bool fromLeft = _hideSide < 0;
                        _facingRight = fromLeft;
                        _vx = fromLeft ? 190f : -190f;
                        _vy = -260f;
                        _state = FoxState.Jump;
                        // 35% chance to return chasing a butterfly!
                        if (_rng.Next(100) < 35) SpawnButterfly();
                    }
                    break;

                case FoxState.ChaseCursor:
                    float dxCur = (_lastCursor.X - SpritePx * 0.5f) - _x;
                    if (Math.Abs(dxCur) < 34f || _stateTimer <= 0f)
                    {
                        _vx = 0;
                        _state = FoxState.Sit;
                        _stateTimer = 4.5f;
                    }
                    else
                    {
                        _facingRight = dxCur > 0;
                        _vx = _facingRight ? 165f : -165f;
                        _x += _vx * dt;
                        float cf = FindSurfaceBelow(_x + SpritePx * 0.5f, _y + SpritePx);
                        if (cf > _y + SpritePx + 8f) _state = FoxState.Fall;
                        else _y = cf - SpritePx;
                    }
                    break;

                case FoxState.ChaseBerry:
                    if (_berry == null) { PickNextAutonomousAction(); break; }
                    float dxB = (_berry.X - SpritePx * 0.45f) - _x;
                    float dyB = _berry.Y - (_y + SpritePx * 0.6f);
                    if (Math.Abs(dxB) < 28f && Math.Abs(dyB) < 42f)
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
                        _vx = _facingRight ? 235f : -235f;
                        _x += _vx * dt;
                        float bf = FindSurfaceBelow(_x + SpritePx * 0.5f, _y + SpritePx);
                        if (bf > _y + SpritePx + 8f) _state = FoxState.Fall;
                        else _y = bf - SpritePx;

                        // Jump up if berry landed on a higher window!
                        if (_berry.OnGround && dyB < -50f && Math.Abs(dxB) < 180f)
                        {
                            _vy = -(float)Math.Sqrt(2f * 1280f * Math.Min(420f, Math.Abs(dyB) + 90f));
                            _state = FoxState.Jump;
                            RetroAudio.PlayJump();
                        }
                    }
                    break;

                case FoxState.ChaseButterfly:
                    if (_butterfly == null) { PickNextAutonomousAction(); break; }
                    float dxF = (_butterfly.X - SpritePx * 0.4f) - _x;
                    float dyF = _butterfly.Y - _y;
                    _facingRight = dxF > 0;
                    _vx = _facingRight ? 230f : -230f;
                    _x += _vx * dt;
                    float ff = FindSurfaceBelow(_x + SpritePx * 0.5f, _y + SpritePx);
                    if (ff > _y + SpritePx + 8f) _state = FoxState.Fall;
                    else _y = ff - SpritePx;

                    // Playful jump toward butterfly!
                    if (Math.Abs(dxF) < 75f && dyF < -35f && dyF > -280f && _rng.Next(100) < 14)
                    {
                        _vy = -440f;
                        _state = FoxState.Jump;
                        RetroAudio.PlayJump();
                    }

                    // Caught butterfly!
                    if (Math.Abs(dxF) < 34f && Math.Abs(dyF) < 42f)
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
                        SpawnParticle(_x + SpritePx * 0.48f, _y + 6, _rng.Next(-14, 15), -38, FoxSprites.GetProp("heart", FoxSprites.HeartSprite), 0.9f, Math.Max(2, _pixelScale - 1));
                    }
                    if (_stateTimer <= 0f) PickNextAutonomousAction();
                    break;

                case FoxState.Sleep:
                    if (floorY > _y + SpritePx + 8f) { _state = FoxState.Fall; break; }
                    _y = floorY - SpritePx;
                    _particleTimer += dt;
                    if (_particleTimer > 1.25f)
                    {
                        _particleTimer = 0f;
                        SpawnParticle(_x + SpritePx * (_facingRight ? 0.72f : 0.18f), _y + SpritePx * 0.25f, 10, -26, FoxSprites.GetProp("zzz", FoxSprites.SleepZSprite), 1.4f, Math.Max(2, _pixelScale - 1));
                    }
                    if (_stateTimer <= 0f) PickNextAutonomousAction();
                    break;

                case FoxState.Vibing:
                    if (floorY > _y + SpritePx + 8f) { _state = FoxState.Fall; break; }
                    _y = floorY - SpritePx;
                    _particleTimer += dt;
                    if (_particleTimer > 0.9f)
                    {
                        _particleTimer = 0f;
                        SpawnParticle(_x + SpritePx * 0.48f, _y, _rng.Next(-16, 17), -34, FoxSprites.GetProp("music", FoxSprites.MusicNoteSprite), 1.2f, Math.Max(2, _pixelScale - 1));
                    }
                    if (_stateTimer <= 0f) PickNextAutonomousAction();
                    break;

                case FoxState.Idle:
                case FoxState.Sit:
                case FoxState.Happy:
                    if (floorY > _y + SpritePx + 8f) { _state = FoxState.Fall; break; }
                    _y = floorY - SpritePx;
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
                case FoxState.Vibing:
                    return ((int)(_animTime * (_state == FoxState.Vibing ? 5f : 2.6f))) % 2 == 0 ? FoxAnim.Sit1 : FoxAnim.Sit2;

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
                    return FoxAnim.Peek;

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

            // Draw berry
            if (_berry != null)
            {
                Bitmap bBmp = FoxSprites.GetProp("berry", FoxSprites.BerrySprite);
                g.DrawImage(bBmp, _berry.X, _berry.Y, bBmp.Width * _pixelScale, bBmp.Height * _pixelScale);
            }

            // Draw butterfly
            if (_butterfly != null)
            {
                bool flap = ((int)(_animTime * 14f)) % 2 == 0;
                Bitmap fBmp = FoxSprites.GetProp(flap ? "bf1" : "bf2", flap ? FoxSprites.Butterfly1 : FoxSprites.Butterfly2);
                int fw = fBmp.Width * Math.Max(2, _pixelScale - 1);
                int fh = fBmp.Height * Math.Max(2, _pixelScale - 1);
                g.DrawImage(fBmp, _butterfly.X, _butterfly.Y, fw, fh);
            }

            // Draw pixel fox (invisible when fully Hidden off-screen)
            if (_state != FoxState.Hidden)
            {
                FoxAnim anim = ResolveCurrentFrame();
                Bitmap foxBmp = FoxSprites.GetFox(anim, _facingRight);
                g.DrawImage(foxBmp, _x, _y, SpritePx, SpritePx);
            }

            // Draw crisp pixel particles (hearts, Zzz, music notes, dust, !)
            for (int i = 0; i < _particles.Count; i++)
            {
                Particle p = _particles[i];
                g.DrawImage(p.Sprite, p.X, p.Y, p.Sprite.Width * p.Scale, p.Sprite.Height * p.Scale);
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
