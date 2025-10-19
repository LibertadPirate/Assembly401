using System;
using CommonAssets.Scripts.Audio;

// Token: 0x02000B1C RID: 2844
public interface GInterface95 : IDisposable
{
	// Token: 0x06005A36 RID: 23094
	void Play(EAudioMovementState movementState, EnvironmentType environment, float distance = 0f, float baseStepVolume = 1f, float blendParameter = 0f, bool stereo = false);

	// Token: 0x06005A37 RID: 23095
	void UpdateSoundRolloff(float rolloff);

	// Token: 0x06005A38 RID: 23096
	void UpdateSurface(BaseBallistic.ESurfaceSound surface);

	// Token: 0x06005A39 RID: 23097
	void UpdateUnderRoofStatus(bool isUnderRoof);
}
