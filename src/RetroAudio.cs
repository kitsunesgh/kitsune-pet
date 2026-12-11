using System;
using System.IO;
using System.Media;

namespace KitsunePet
{
    // Pure in-memory soft retro 8-bit chiptune sound effects (zero external WAV files!)
    public static class RetroAudio
    {
        public static bool Enabled = true;

        public static void PlayHappy()
        {
            if (!Enabled) return;
            PlayNotes(new[] { 660.0, 880.0, 1174.0 }, 52, 0.13);
        }

        public static void PlayJump()
        {
            if (!Enabled) return;
            PlaySweep(360.0, 740.0, 90, 0.11);
        }

        public static void PlayEat()
        {
            if (!Enabled) return;
            PlayNotes(new[] { 520.0, 640.0, 780.0 }, 42, 0.12);
        }

        public static void PlayPeek()
        {
            if (!Enabled) return;
            PlayNotes(new[] { 740.0, 988.0 }, 48, 0.10);
        }

        public static void PlayPickup()
        {
            if (!Enabled) return;
            PlaySweep(440.0, 640.0, 68, 0.11);
        }

        public static void PlayBonk()
        {
            if (!Enabled) return;
            // Comic soft bonk + wobbly dizzy chime when landing from high up
            PlayNotes(new[] { 220.0, 155.0, 420.0, 340.0, 460.0 }, 52, 0.14);
        }

        public static void PlayStartle()
        {
            if (!Enabled) return;
            PlaySweep(520.0, 1120.0, 75, 0.12);
        }

        public static void PlaySneeze()
        {
            if (!Enabled) return;
            PlayNotes(new[] { 680.0, 1080.0, 420.0 }, 38, 0.11);
        }

        public static void PlayStretch()
        {
            if (!Enabled) return;
            PlaySweep(300.0, 490.0, 140, 0.09);
        }

        private static void PlayNotes(double[] freqs, int noteMs, double vol)
        {
            try
            {
                const int sampleRate = 22050;
                int samplesPerNote = (sampleRate * noteMs) / 1000;
                int totalSamples = samplesPerNote * freqs.Length;
                byte[] wav = BuildWavHeader(totalSamples, sampleRate);
                using (MemoryStream ms = new MemoryStream())
                {
                    ms.Write(wav, 0, wav.Length);
                    for (int n = 0; n < freqs.Length; n++)
                    {
                        double f = freqs[n];
                        for (int i = 0; i < samplesPerNote; i++)
                        {
                            double t = (double)i / sampleRate;
                            double env = 1.0 - ((double)i / samplesPerNote) * 0.72;
                            double wave = Math.Sin(2.0 * Math.PI * f * t) * 0.75 +
                                          (Math.Sin(2.0 * Math.PI * f * t) >= 0 ? 0.25 : -0.25);
                            short sample = (short)(wave * env * vol * 32767.0);
                            ms.WriteByte((byte)(sample & 0xFF));
                            ms.WriteByte((byte)((sample >> 8) & 0xFF));
                        }
                    }
                    ms.Position = 0;
                    SoundPlayer sp = new SoundPlayer(ms);
                    sp.Play();
                }
            }
            catch
            {
                // Ignore audio device errors silently
            }
        }

        private static void PlaySweep(double startF, double endF, int durationMs, double vol)
        {
            try
            {
                const int sampleRate = 22050;
                int totalSamples = (sampleRate * durationMs) / 1000;
                byte[] wav = BuildWavHeader(totalSamples, sampleRate);
                using (MemoryStream ms = new MemoryStream())
                {
                    ms.Write(wav, 0, wav.Length);
                    double phase = 0;
                    for (int i = 0; i < totalSamples; i++)
                    {
                        double frac = (double)i / totalSamples;
                        double f = startF + (endF - startF) * frac;
                        phase += 2.0 * Math.PI * f / sampleRate;
                        double env = 1.0 - frac * 0.85;
                        short sample = (short)(Math.Sin(phase) * env * vol * 32767.0);
                        ms.WriteByte((byte)(sample & 0xFF));
                        ms.WriteByte((byte)((sample >> 8) & 0xFF));
                    }
                    ms.Position = 0;
                    SoundPlayer sp = new SoundPlayer(ms);
                    sp.Play();
                }
            }
            catch
            {
                // Ignore
            }
        }

        private static byte[] BuildWavHeader(int sampleCount, int sampleRate)
        {
            int dataLen = sampleCount * 2;
            byte[] h = new byte[44];
            System.Text.Encoding.ASCII.GetBytes("RIFF").CopyTo(h, 0);
            BitConverter.GetBytes(36 + dataLen).CopyTo(h, 4);
            System.Text.Encoding.ASCII.GetBytes("WAVE").CopyTo(h, 8);
            System.Text.Encoding.ASCII.GetBytes("fmt ").CopyTo(h, 12);
            BitConverter.GetBytes(16).CopyTo(h, 16);
            BitConverter.GetBytes((short)1).CopyTo(h, 20);
            BitConverter.GetBytes((short)1).CopyTo(h, 22);
            BitConverter.GetBytes(sampleRate).CopyTo(h, 24);
            BitConverter.GetBytes(sampleRate * 2).CopyTo(h, 28);
            BitConverter.GetBytes((short)2).CopyTo(h, 32);
            BitConverter.GetBytes((short)16).CopyTo(h, 34);
            System.Text.Encoding.ASCII.GetBytes("data").CopyTo(h, 36);
            BitConverter.GetBytes(dataLen).CopyTo(h, 40);
            return h;
        }
    }
}
