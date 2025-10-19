using System;
using Comfort.Common;
using EFT.Animations;

// Token: 0x020016E0 RID: 5856
public class GClass2792
{
	// Token: 0x17001D72 RID: 7538
	// (get) Token: 0x0600B86F RID: 47215 RVA: 0x001F15AC File Offset: 0x001EF7AC
	public float Single_0
	{
		get
		{
			if (!this.Bool_0)
			{
				return 1f;
			}
			return Singleton<SharedGameSettingsClass>.Instance.Game.Settings.HeadBobbing.Value;
		}
	}

	// Token: 0x0600B870 RID: 47216 RVA: 0x001F15D5 File Offset: 0x001EF7D5
	public GClass2792(EFT.Animations.Val val)
	{
		this.Val_0 = val;
	}

	// Token: 0x0600B871 RID: 47217 RVA: 0x0052A4A0 File Offset: 0x005286A0
	public void Initialize(Spring rootRotation, Spring handsPosition, Spring handsRotation, bool isHeadBobbing = false)
	{
		switch (this.Val_0.To)
		{
		case EFT.Animations.Target.CameraRotation:
			this.Spring_0 = rootRotation;
			this.Bool_0 = isHeadBobbing;
			break;
		case EFT.Animations.Target.HandsPosition:
			this.Spring_0 = handsPosition;
			break;
		case EFT.Animations.Target.HandsRotation:
			this.Spring_0 = handsRotation;
			break;
		}
		this.Int_0 = (int)this.Val_0.Component;
	}

	// Token: 0x0600B872 RID: 47218 RVA: 0x001F15EF File Offset: 0x001EF7EF
	public void ProcessZero()
	{
		this.Spring_0.AddZero();
	}

	// Token: 0x0600B873 RID: 47219 RVA: 0x001F15FC File Offset: 0x001EF7FC
	public void Process(float value)
	{
		this.Spring_0.AddAcceleration(this.Int_0, value * this.Val_0.Intensity * this.Intensity * this.Single_0);
	}

	// Token: 0x0600B874 RID: 47220 RVA: 0x001F162A File Offset: 0x001EF82A
	public void ProcessRaw(float value)
	{
		this.Spring_0.AddAcceleration(this.Int_0, value * this.Val_0.Intensity / this.Spring_0.InputIntensity * this.Intensity * this.Single_0);
	}

	// Token: 0x0400944A RID: 37962
	[NonSerialized]
	public EFT.Animations.Val Val_0;

	// Token: 0x0400944B RID: 37963
	public float Intensity = 1f;

	// Token: 0x0400944C RID: 37964
	[NonSerialized]
	public Spring Spring_0;

	// Token: 0x0400944D RID: 37965
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400944E RID: 37966
	[NonSerialized]
	public bool Bool_0;
}
