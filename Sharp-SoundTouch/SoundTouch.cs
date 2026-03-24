using System.Runtime.InteropServices;

namespace Sharp_SoundTouch
{
    public static unsafe partial class SoundTouch
    {
        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("HANDLE")]
        public static extern void* soundtouch_createInstance();

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void soundtouch_destroyInstance([NativeTypeName("HANDLE")] void* h);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const char *")]
        public static extern sbyte* soundtouch_getVersionString();

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void soundtouch_getVersionString2([NativeTypeName("char *")] sbyte* versionString, int bufferSize);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("unsigned int")]
        public static extern uint soundtouch_getVersionId();

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void soundtouch_setRate([NativeTypeName("HANDLE")] void* h, float newRate);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void soundtouch_setTempo([NativeTypeName("HANDLE")] void* h, float newTempo);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void soundtouch_setRateChange([NativeTypeName("HANDLE")] void* h, float newRate);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void soundtouch_setTempoChange([NativeTypeName("HANDLE")] void* h, float newTempo);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void soundtouch_setPitch([NativeTypeName("HANDLE")] void* h, float newPitch);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void soundtouch_setPitchOctaves([NativeTypeName("HANDLE")] void* h, float newPitch);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void soundtouch_setPitchSemiTones([NativeTypeName("HANDLE")] void* h, float newPitch);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int soundtouch_setChannels([NativeTypeName("HANDLE")] void* h, [NativeTypeName("unsigned int")] uint numChannels);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int soundtouch_setSampleRate([NativeTypeName("HANDLE")] void* h, [NativeTypeName("unsigned int")] uint srate);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int soundtouch_flush([NativeTypeName("HANDLE")] void* h);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int soundtouch_putSamples([NativeTypeName("HANDLE")] void* h, [NativeTypeName("const float *")] float* samples, [NativeTypeName("unsigned int")] uint numSamples);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void soundtouch_putSamples_i16([NativeTypeName("HANDLE")] void* h, [NativeTypeName("const short *")] short* samples, [NativeTypeName("unsigned int")] uint numSamples);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void soundtouch_clear([NativeTypeName("HANDLE")] void* h);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int soundtouch_setSetting([NativeTypeName("HANDLE")] void* h, int settingId, int value);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int soundtouch_getSetting([NativeTypeName("HANDLE")] void* h, int settingId);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("unsigned int")]
        public static extern uint soundtouch_numUnprocessedSamples([NativeTypeName("HANDLE")] void* h);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("unsigned int")]
        public static extern uint soundtouch_receiveSamples([NativeTypeName("HANDLE")] void* h, float* outBuffer, [NativeTypeName("unsigned int")] uint maxSamples);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("unsigned int")]
        public static extern uint soundtouch_receiveSamples_i16([NativeTypeName("HANDLE")] void* h, short* outBuffer, [NativeTypeName("unsigned int")] uint maxSamples);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("unsigned int")]
        public static extern uint soundtouch_numSamples([NativeTypeName("HANDLE")] void* h);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int soundtouch_isEmpty([NativeTypeName("HANDLE")] void* h);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("HANDLE")]
        public static extern void* bpm_createInstance(int numChannels, int sampleRate);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void bpm_destroyInstance([NativeTypeName("HANDLE")] void* h);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void bpm_putSamples([NativeTypeName("HANDLE")] void* h, [NativeTypeName("const float *")] float* samples, [NativeTypeName("unsigned int")] uint numSamples);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void bpm_putSamples_i16([NativeTypeName("HANDLE")] void* h, [NativeTypeName("const short *")] short* samples, [NativeTypeName("unsigned int")] uint numSamples);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern float bpm_getBpm([NativeTypeName("HANDLE")] void* h);

        [DllImport("SoundTouchDLL", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int bpm_getBeats([NativeTypeName("HANDLE")] void* h, float* pos, float* strength, int count);
    }
}
