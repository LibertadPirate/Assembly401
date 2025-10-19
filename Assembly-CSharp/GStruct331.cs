using System;
using EFT;

// Token: 0x02001764 RID: 5988
public struct GStruct331
{
	// Token: 0x17001E06 RID: 7686
	// (get) Token: 0x0600BC64 RID: 48228 RVA: 0x001F4BF4 File Offset: 0x001F2DF4
	public bool IsSprint
	{
		get
		{
			return this.Bool_2;
		}
	}

	// Token: 0x0600BC65 RID: 48229 RVA: 0x001F4BFC File Offset: 0x001F2DFC
	public void EnableJump(bool value)
	{
		this.Bool_0 = value;
	}

	// Token: 0x0600BC66 RID: 48230 RVA: 0x001F4C05 File Offset: 0x001F2E05
	public void EnableProne(bool value)
	{
		this.Bool_1 = value;
	}

	// Token: 0x0600BC67 RID: 48231 RVA: 0x001F4C0E File Offset: 0x001F2E0E
	public void EnableSprint(bool value)
	{
		this.Bool_2 = value;
	}

	// Token: 0x0600BC68 RID: 48232 RVA: 0x001F4C17 File Offset: 0x001F2E17
	public void EnableInert(bool value)
	{
		this.Bool_3 = value;
	}

	// Token: 0x0600BC69 RID: 48233 RVA: 0x001F4C20 File Offset: 0x001F2E20
	public void EnableLanding(bool value)
	{
		this.Bool_4 = value;
	}

	// Token: 0x0600BC6A RID: 48234 RVA: 0x001F4C29 File Offset: 0x001F2E29
	public void EnableProneReload(bool value)
	{
		this.Bool_5 = value;
	}

	// Token: 0x0600BC6B RID: 48235 RVA: 0x001F4C32 File Offset: 0x001F2E32
	public void EnableClimb(bool value)
	{
		this.Bool_7 = value;
	}

	// Token: 0x0600BC6C RID: 48236 RVA: 0x001F4C3B File Offset: 0x001F2E3B
	public void EnableVault(bool value)
	{
		this.Bool_6 = value;
	}

	// Token: 0x0600BC6D RID: 48237 RVA: 0x001F4C44 File Offset: 0x001F2E44
	public void SetBlindFireFloat(float blindFireFloat)
	{
		this.Float_0 = blindFireFloat;
	}

	// Token: 0x0600BC6E RID: 48238 RVA: 0x0052EF24 File Offset: 0x0052D124
	public void Apply(PlayerAnimator animator)
	{
		animator.EnableInert(this.Bool_3);
		animator.EnableJump(this.Bool_0);
		animator.EnableProne(this.Bool_1);
		animator.EnableSprint(this.Bool_2);
		animator.EnableLanding(this.Bool_4);
		animator.EnableProneReload(this.Bool_5);
		animator.SetBlindFireFloat(this.Float_0);
	}

	// Token: 0x040096A2 RID: 38562
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040096A3 RID: 38563
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040096A4 RID: 38564
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x040096A5 RID: 38565
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x040096A6 RID: 38566
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x040096A7 RID: 38567
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x040096A8 RID: 38568
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x040096A9 RID: 38569
	[NonSerialized]
	public bool Bool_7;

	// Token: 0x040096AA RID: 38570
	[NonSerialized]
	public float Float_0;
}
