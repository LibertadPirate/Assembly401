using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using UnityEngine;

// Token: 0x0200137E RID: 4990
public class GClass2412 : GInterface240, GInterface241
{
	// Token: 0x06009F96 RID: 40854 RVA: 0x004DEEA8 File Offset: 0x004DD0A8
	public static GClass2412 GetKey(KeyCode key, bool ignorePool = false)
	{
		if (ignorePool)
		{
			return new GClass2412(key);
		}
		GClass2412 gclass;
		if (GClass2412.Dictionary_0.TryGetValue(key, out gclass))
		{
			return gclass;
		}
		gclass = new GClass2412(key);
		GClass2412.Dictionary_0.Add(key, gclass);
		return gclass;
	}

	// Token: 0x17001783 RID: 6019
	// (get) Token: 0x06009F97 RID: 40855 RVA: 0x001E2152 File Offset: 0x001E0352
	public bool IsAxis
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17001784 RID: 6020
	// (get) Token: 0x06009F98 RID: 40856 RVA: 0x001E2155 File Offset: 0x001E0355
	// (set) Token: 0x06009F99 RID: 40857 RVA: 0x001E215D File Offset: 0x001E035D
	public GClass2408 InUseBy { get; set; }

	// Token: 0x17001785 RID: 6021
	// (get) Token: 0x06009F9A RID: 40858 RVA: 0x001E2166 File Offset: 0x001E0366
	// (set) Token: 0x06009F9B RID: 40859 RVA: 0x001E216E File Offset: 0x001E036E
	public bool ReleaseNextFrame { get; set; }

	// Token: 0x17001786 RID: 6022
	// (get) Token: 0x06009F9C RID: 40860 RVA: 0x001E2177 File Offset: 0x001E0377
	// (set) Token: 0x06009F9D RID: 40861 RVA: 0x001E217F File Offset: 0x001E037F
	public EKeyPress Press { get; set; }

	// Token: 0x06009F9E RID: 40862 RVA: 0x004DEEE4 File Offset: 0x004DD0E4
	public void Update()
	{
		int num = Input.GetKey(this.Key) ? 1 : 0;
		this.Press = InputManager.UpdateInputMatrix[num, (int)this.Press];
	}

	// Token: 0x06009F9F RID: 40863 RVA: 0x001E2188 File Offset: 0x001E0388
	public override int GetHashCode()
	{
		return this.Key.GetHashCode();
	}

	// Token: 0x06009FA0 RID: 40864 RVA: 0x001E219B File Offset: 0x001E039B
	public float GetValue()
	{
		return (float)((this.Press == EKeyPress.Down || this.Press == EKeyPress.Hold) ? 1 : 0);
	}

	// Token: 0x06009FA1 RID: 40865 RVA: 0x001E21B4 File Offset: 0x001E03B4
	public GClass2412(KeyCode key)
	{
		this.Key = key;
	}

	// Token: 0x06009FA2 RID: 40866 RVA: 0x004DEF1C File Offset: 0x004DD11C
	public override string ToString()
	{
		return this.Key.ToString() + " " + this.Press.ToString();
	}

	// Token: 0x04008284 RID: 33412
	[NonSerialized]
	public static Dictionary<KeyCode, GClass2412> Dictionary_0 = new Dictionary<KeyCode, GClass2412>();

	// Token: 0x04008285 RID: 33413
	public readonly KeyCode Key;

	// Token: 0x04008286 RID: 33414
	[CompilerGenerated]
	[NonSerialized]
	public GClass2408 Gclass2408_0;

	// Token: 0x04008287 RID: 33415
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04008288 RID: 33416
	[CompilerGenerated]
	[NonSerialized]
	public EKeyPress EkeyPress_0;
}
