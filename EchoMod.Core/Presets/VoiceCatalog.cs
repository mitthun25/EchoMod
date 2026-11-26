namespace EchoMod.Core.Presets;

public static class VoiceCatalog
{
    public static List<VoicePreset> GetAllPresets()
    {
        return new List<VoicePreset>
        {
            // === VOICEMOD CLASSICS ===
            new VoicePreset
            {
                Id = "clean",
                Name = "Clean Studio",
                Description = "Crystal-clear studio broadcast voice with noise reduction.",
                IconEmoji = "🎙️",
                Category = VoiceCategory.Classics,
                PitchFactor = 1.0f,
                FormantFactor = 1.0f,
                ClarityEnabled = true,
                MasterGain = 1.1f
            },
            new VoicePreset
            {
                Id = "cave",
                Name = "Echo Cave",
                Description = "Atmospheric deep acoustic cave resonance.",
                IconEmoji = "🏔️",
                Category = VoiceCategory.Classics,
                PitchFactor = 0.95f,
                FormantFactor = 0.95f,
                ReverbRoomSize = 0.85f,
                ReverbMix = 0.45f,
                EchoDelayMs = 280f,
                EchoMix = 0.25f,
                ClarityEnabled = true,
                MasterGain = 1.05f
            },
            new VoicePreset
            {
                Id = "titan",
                Name = "Titan (Deep Bass)",
                Description = "Heavy bass sub-octave chest voice for commanding presence.",
                IconEmoji = "🗿",
                Category = VoiceCategory.Classics,
                PitchFactor = 0.72f,
                FormantFactor = 0.82f,
                ClarityEnabled = true,
                DistortionDrive = 0.08f,
                MasterGain = 1.25f
            },
            new VoicePreset
            {
                Id = "chipmunk",
                Name = "Chipmunk",
                Description = "High-pitched energetic cartoon critter.",
                IconEmoji = "🐿️",
                Category = VoiceCategory.Classics,
                PitchFactor = 1.65f,
                FormantFactor = 1.45f,
                ClarityEnabled = true,
                MasterGain = 1.15f
            },
            new VoicePreset
            {
                Id = "radio",
                Name = "Walkie-Talkie Radio",
                Description = "Bandpass filtered military comms transceiver.",
                IconEmoji = "📻",
                Category = VoiceCategory.Classics,
                HighPassCutoffHz = 450f,
                LowPassCutoffHz = 3200f,
                DistortionDrive = 0.22f,
                ClarityEnabled = true,
                MasterGain = 1.3f
            },
            new VoicePreset
            {
                Id = "demon",
                Name = "Demon",
                Description = "Sinister pitched down growl with subtle dark distortion.",
                IconEmoji = "😈",
                Category = VoiceCategory.Classics,
                PitchFactor = 0.65f,
                FormantFactor = 0.75f,
                DistortionDrive = 0.18f,
                ReverbRoomSize = 0.6f,
                ReverbMix = 0.25f,
                ClarityEnabled = true,
                MasterGain = 1.2f
            },
            new VoicePreset
            {
                Id = "egirl",
                Name = "E-Girl",
                Description = "Bright, sweet high-timbre anime streamer voice.",
                IconEmoji = "💖",
                Category = VoiceCategory.Classics,
                PitchFactor = 1.32f,
                FormantFactor = 1.22f,
                ClarityEnabled = true,
                MasterGain = 1.15f
            },

            // === ROBOTIC ===
            new VoicePreset
            {
                Id = "robot",
                Name = "Cyborg Vocoder",
                Description = "Classic 90s cybernetic ring-modulated android.",
                IconEmoji = "🤖",
                Category = VoiceCategory.Robotic,
                RobotFrequency = 85f,
                RobotMix = 0.85f,
                ClarityEnabled = true,
                MasterGain = 1.15f
            },
            new VoicePreset
            {
                Id = "astronaut",
                Name = "Astronaut Helmet",
                Description = "Apollo lunar mission comms radio with helmet resonance.",
                IconEmoji = "👨‍🚀",
                Category = VoiceCategory.Robotic,
                HighPassCutoffHz = 500f,
                LowPassCutoffHz = 2800f,
                EchoDelayMs = 120f,
                EchoMix = 0.18f,
                ClarityEnabled = true,
                MasterGain = 1.25f
            },

            // === ANIME ===
            new VoicePreset
            {
                Id = "anime_chibi",
                Name = "Chibi Girl",
                Description = "Ultra cute high-pitched anime character.",
                IconEmoji = "🌸",
                Category = VoiceCategory.Anime,
                PitchFactor = 1.48f,
                FormantFactor = 1.35f,
                ClarityEnabled = true,
                MasterGain = 1.18f
            },
            new VoicePreset
            {
                Id = "anime_shonen",
                Name = "Shonen Hero",
                Description = "Determined, energetic youthful anime protagonist.",
                IconEmoji = "🔥",
                Category = VoiceCategory.Anime,
                PitchFactor = 1.12f,
                FormantFactor = 1.08f,
                DistortionDrive = 0.05f,
                ClarityEnabled = true,
                MasterGain = 1.15f
            },
            new VoicePreset
            {
                Id = "anime_tsundere",
                Name = "Tsundere",
                Description = "Feisty, sharp treble-forward anime heroine.",
                IconEmoji = "💢",
                Category = VoiceCategory.Anime,
                PitchFactor = 1.36f,
                FormantFactor = 1.28f,
                ClarityEnabled = true,
                MasterGain = 1.15f
            },
            new VoicePreset
            {
                Id = "anime_sensei",
                Name = "Wise Sensei",
                Description = "Deep, warm elder master with serene acoustic reverb.",
                IconEmoji = "🍵",
                Category = VoiceCategory.Anime,
                PitchFactor = 0.85f,
                FormantFactor = 0.88f,
                ReverbRoomSize = 0.45f,
                ReverbMix = 0.20f,
                ClarityEnabled = true,
                MasterGain = 1.12f
            },
            new VoicePreset
            {
                Id = "anime_mecha",
                Name = "Mecha Pilot",
                Description = "High-tech cockpit heads-up radio transmission.",
                IconEmoji = "🚀",
                Category = VoiceCategory.Anime,
                PitchFactor = 1.05f,
                HighPassCutoffHz = 350f,
                LowPassCutoffHz = 3800f,
                RobotFrequency = 45f,
                RobotMix = 0.15f,
                ClarityEnabled = true,
                MasterGain = 1.2f
            },
            new VoicePreset
            {
                Id = "anime_magical_girl",
                Name = "Magical Girl",
                Description = "Shimmering, ethereal, sparkling vocal aura.",
                IconEmoji = "✨",
                Category = VoiceCategory.Anime,
                PitchFactor = 1.42f,
                FormantFactor = 1.30f,
                ReverbRoomSize = 0.65f,
                ReverbMix = 0.30f,
                ClarityEnabled = true,
                MasterGain = 1.15f
            },

            // === ACCENTS ===
            new VoicePreset
            {
                Id = "accent_australian",
                Name = "Australian Accent",
                Description = "Bright, twangy, rising inflection formant profile.",
                IconEmoji = "🦘",
                Category = VoiceCategory.Accents,
                PitchFactor = 1.06f,
                FormantFactor = 1.14f,
                ClarityEnabled = true,
                MasterGain = 1.12f
            },
            new VoicePreset
            {
                Id = "accent_turkey",
                Name = "Turkish Accent",
                Description = "Fronted vowel resonance with crisp melodic cadence.",
                IconEmoji = "🇹🇷",
                Category = VoiceCategory.Accents,
                PitchFactor = 0.98f,
                FormantFactor = 1.06f,
                ClarityEnabled = true,
                MasterGain = 1.12f
            },
            new VoicePreset
            {
                Id = "accent_usa",
                Name = "USA American Accent",
                Description = "Punchy rhotic mid-range with crisp studio presence.",
                IconEmoji = "🇺🇸",
                Category = VoiceCategory.Accents,
                PitchFactor = 1.00f,
                FormantFactor = 1.04f,
                ClarityEnabled = true,
                MasterGain = 1.15f
            },
            new VoicePreset
            {
                Id = "accent_russian",
                Name = "Russian Accent",
                Description = "Deep palatalized dark chest resonance with hard consonants.",
                IconEmoji = "🪆",
                Category = VoiceCategory.Accents,
                PitchFactor = 0.92f,
                FormantFactor = 0.88f,
                ClarityEnabled = true,
                MasterGain = 1.15f
            },
            new VoicePreset
            {
                Id = "accent_french",
                Name = "French Accent",
                Description = "Soft nasal warmth with smooth, melodic cadence.",
                IconEmoji = "🥐",
                Category = VoiceCategory.Accents,
                PitchFactor = 1.04f,
                FormantFactor = 1.09f,
                ReverbRoomSize = 0.25f,
                ReverbMix = 0.12f,
                ClarityEnabled = true,
                MasterGain = 1.10f
            },
            new VoicePreset
            {
                Id = "accent_arabic",
                Name = "Arabic Accent",
                Description = "Rich pharyngeal depth with emphatic articulation.",
                IconEmoji = "🕌",
                Category = VoiceCategory.Accents,
                PitchFactor = 0.94f,
                FormantFactor = 0.91f,
                ClarityEnabled = true,
                MasterGain = 1.14f
            },
            new VoicePreset
            {
                Id = "accent_japanese",
                Name = "Japanese Accent",
                Description = "Clean, light open-vowel pitch-accent cadence.",
                IconEmoji = "⛩️",
                Category = VoiceCategory.Accents,
                PitchFactor = 1.08f,
                FormantFactor = 1.12f,
                ClarityEnabled = true,
                MasterGain = 1.12f
            },
            new VoicePreset
            {
                Id = "accent_chinese",
                Name = "Chinese Accent",
                Description = "Crisp tonal contour with articulated dynamic presence.",
                IconEmoji = "🐉",
                Category = VoiceCategory.Accents,
                PitchFactor = 1.05f,
                FormantFactor = 1.10f,
                ClarityEnabled = true,
                MasterGain = 1.12f
            },
            new VoicePreset
            {
                Id = "accent_spanish",
                Name = "Spanish Accent",
                Description = "Vibrant, rhythmic, bright energetic cadence.",
                IconEmoji = "💃",
                Category = VoiceCategory.Accents,
                PitchFactor = 1.03f,
                FormantFactor = 1.07f,
                ClarityEnabled = true,
                MasterGain = 1.12f
            },
            new VoicePreset
            {
                Id = "accent_british",
                Name = "British Accent",
                Description = "Crisp Received Pronunciation with refined upper-mid clarity.",
                IconEmoji = "👑",
                Category = VoiceCategory.Accents,
                PitchFactor = 0.97f,
                FormantFactor = 1.05f,
                ClarityEnabled = true,
                MasterGain = 1.12f
            }
        };
    }
}
