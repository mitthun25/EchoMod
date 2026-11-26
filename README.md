# 🎙️ EchoMod — Real-Time Voice Changer, Voice Maker & Soundboard

**EchoMod** is a sleek, fine-tuned, low-latency real-time voice changer and soundboard suite engineered specifically for Windows, Discord, Roblox, and gaming.

Built as an open-source, lightweight alternative to Voicemod, EchoMod provides direct in-app audio device selection (eliminating Bluetooth earbud routing issues), fine-tuned vocal DSP, live custom voice making, and automated cloud builds.

---

## ✨ Features

- **🎤 Voicebox Preset Library**:
  - **Voicemod Classics**: Clean Studio, Echo Cave, Titan (Sub-Bass), Cyborg Vocoder, Chipmunk, Walkie-Talkie Radio, Demon, E-Girl, Astronaut.
  - **Anime Collection**: Chibi Girl, Shonen Hero, Tsundere, Wise Sensei, Mecha Pilot, Magical Girl.
  - **Accents Collection**: Australian, Turkish, USA American, Russian, French, Arabic, Japanese, Chinese, Spanish, British.
- **🎛️ Voice Maker (Custom DSP Studio)**:
  - Real-time sliders for **Pitch** (-12 to +12 semitones), **Formant** (Deep chest vs high anime timbre), **Robotizer Ring Modulator**, **Reverb Space**, **Delay/Echo**, **Distortion Drive**, and **Clarity Presence EQ**.
- **🎧 Direct In-App Device Selection (The Bluetooth Earbud Fix)**:
  - Explicitly select your **Microphone** (e.g., *Headset OnePlus Nord Buds 4 Pro*) and **Headphones** directly in the UI.
  - Real-time green VU input meter to visually confirm your voice is being picked up.
- **🔊 Voicemod Master Dock**:
  - Instant **Voice Changer** master toggle (ON / OFF).
  - Dedicated **Hear Myself** toggle with independent **Volume Slider (0% - 200%)**.
  - One-click **Mute Mic** switch.
  - Dynamic **Background Noise Gate** threshold slider.
- **📢 Soundboard Player**:
  - Hotkey-triggered meme sounds and sound effects routed simultaneously to your headphones and Discord/game teammates.
- **⚡ Zero Setup Required**:
  - Runs 100% locally on CPU with ultra-low latency (~20ms WASAPI buffers).

---

## 🎧 Fixing the "I Can Only Hear My Own Voice" Issue

If you wear Bluetooth earbuds (such as the OnePlus Nord Buds 4 Pro) and hear your normal voice in every voice changer:

1. **Disable Earbud Hardware Sidetone / Transparency Mode**:
   - OnePlus Nord Buds automatically activate **Transparency Mode** whenever Windows accesses the microphone, pumping your acoustic voice directly into your ears with 0ms latency.
   - **Fix**: Pinch or hold the earbud stem to switch from *Transparency Mode* to **ANC (Active Noise Cancellation)** or **Off**.
2. **Select the Correct Microphone & Headphones in EchoMod**:
   - Go to **⚙️ Audio Devices** in EchoMod.
   - Set **INPUT DEVICE** to your *OnePlus Nord Buds 4 Pro Headset*.
   - Set **OUTPUT DEVICE** to your *OnePlus Nord Buds 4 Pro Headphones*.
3. **Turn On "Hear Myself"**:
   - On the bottom bar, ensure **HEAR MYSELF** is set to **ON**, and raise the volume slider to 100%.

---

## 🎮 Discord & Roblox Setup

1. In EchoMod, go to **⚙️ Audio Devices** and verify **VB-CABLE** shows green.
2. In **Discord** (User Settings ➔ Voice & Video):
   - **Input Device**: Select `CABLE Output (VB-Audio Virtual Cable)`.
   - **Output Device**: Select your `Headphones (OnePlus Nord Buds 4 Pro)`.
3. In **Roblox**:
   - Go to Settings ➔ Audio ➔ Input Device ➔ Select `CABLE Output`.

---

## 🛠️ Automated Cloud Builds

Every commit to `main` automatically triggers GitHub Actions to build a self-contained single-file Windows x64 distribution package. Download the latest compiled `.zip` directly from the **Actions** tab under **Artifacts**!

---

## 📄 License
MIT License.
