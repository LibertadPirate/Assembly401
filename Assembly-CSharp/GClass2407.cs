using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InputSystem;

// Token: 0x02001379 RID: 4985
public class GClass2407 : GInterface240, GInterface241
{
	// Token: 0x06009F6C RID: 40812 RVA: 0x004DEBF8 File Offset: 0x004DCDF8
	public static GClass2407 GetAxis(string axisName, bool positiveAxis, float deadZone, float sensitivity)
	{
		string key = axisName + (positiveAxis ? "+" : "-");
		GClass2407 gclass;
		if (!GClass2407.Dictionary_0.TryGetValue(key, out gclass))
		{
			gclass = new GClass2407(axisName, (float)(positiveAxis ? 1 : -1), deadZone, sensitivity);
			GClass2407.Dictionary_0.Add(key, gclass);
		}
		gclass.method_0(axisName);
		return gclass;
	}

	// Token: 0x1700177A RID: 6010
	// (get) Token: 0x06009F6D RID: 40813 RVA: 0x001E1FF6 File Offset: 0x001E01F6
	public bool IsAxis
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700177B RID: 6011
	// (get) Token: 0x06009F6E RID: 40814 RVA: 0x001E1FF9 File Offset: 0x001E01F9
	// (set) Token: 0x06009F6F RID: 40815 RVA: 0x001E2001 File Offset: 0x001E0201
	public GClass2408 InUseBy { get; set; }

	// Token: 0x1700177C RID: 6012
	// (get) Token: 0x06009F70 RID: 40816 RVA: 0x001E200A File Offset: 0x001E020A
	// (set) Token: 0x06009F71 RID: 40817 RVA: 0x001E2012 File Offset: 0x001E0212
	public bool ReleaseNextFrame { get; set; }

	// Token: 0x1700177D RID: 6013
	// (get) Token: 0x06009F72 RID: 40818 RVA: 0x001E201B File Offset: 0x001E021B
	// (set) Token: 0x06009F73 RID: 40819 RVA: 0x001E2023 File Offset: 0x001E0223
	public EKeyPress Press { get; set; }

	// Token: 0x06009F74 RID: 40820 RVA: 0x001E202C File Offset: 0x001E022C
	public override string ToString()
	{
		return this.String_0 + ((this.Float_2 > 0f) ? "+" : "-");
	}

	// Token: 0x06009F75 RID: 40821 RVA: 0x004DEC50 File Offset: 0x004DCE50
	public void Update()
	{
		int num = (this.Ginterface241_0.GetValue() == this.Float_2) ? 1 : 0;
		this.Press = InputManager.UpdateInputMatrix[num, (int)this.Press];
	}

	// Token: 0x06009F76 RID: 40822 RVA: 0x004DEC8C File Offset: 0x004DCE8C
	public override int GetHashCode()
	{
		int hashCode = this.String_0.GetHashCode();
		float float_ = this.Float_2;
		return hashCode + float_.GetHashCode();
	}

	// Token: 0x06009F77 RID: 40823 RVA: 0x004DECB4 File Offset: 0x004DCEB4
	public float GetValue()
	{
		float value = this.Ginterface241_0.GetValue();
		if (GamePlayerOwner.IgnoreInputInNPCDialog && GamePlayerOwner.MyPlayer.IsResettingLook)
		{
			return 0f;
		}
		if (this.Float_2 * value <= this.Float_2 * this.Float_0)
		{
			return 0f;
		}
		return this.Float_1 * (this.Float_2 * value - this.Float_0) / (1f - this.Float_0);
	}

	// Token: 0x06009F78 RID: 40824 RVA: 0x001E2052 File Offset: 0x001E0252
	public GInterface241 GetActualAxis()
	{
		return this.Ginterface241_0;
	}

	// Token: 0x06009F79 RID: 40825 RVA: 0x001E205A File Offset: 0x001E025A
	public void method_0(string axisName)
	{
		this.Ginterface241_0 = GClass2405.GetAxisUpdater(axisName);
	}

	// Token: 0x06009F7A RID: 40826 RVA: 0x001E2068 File Offset: 0x001E0268
	public GClass2407(string axisName, float sign, float deadZone, float sensitivity)
	{
		this.String_0 = axisName;
		this.Float_2 = sign;
		this.Float_0 = deadZone;
		this.Float_1 = sensitivity;
	}

	// Token: 0x0400826C RID: 33388
	[NonSerialized]
	public static Dictionary<string, GClass2407> Dictionary_0 = new Dictionary<string, GClass2407>();

	// Token: 0x0400826D RID: 33389
	[NonSerialized]
	public string String_0;

	// Token: 0x0400826E RID: 33390
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400826F RID: 33391
	[NonSerialized]
	public float Float_1;

	// Token: 0x04008270 RID: 33392
	[NonSerialized]
	public float Float_2;

	// Token: 0x04008271 RID: 33393
	[NonSerialized]
	public GInterface241 Ginterface241_0;

	// Token: 0x04008272 RID: 33394
	[CompilerGenerated]
	[NonSerialized]
	public GClass2408 Gclass2408_0;

	// Token: 0x04008273 RID: 33395
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04008274 RID: 33396
	[CompilerGenerated]
	[NonSerialized]
	public EKeyPress EkeyPress_0;
}
