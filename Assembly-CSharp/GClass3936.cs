using System;
using EFT;
using EFT.InputSystem;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x0200206C RID: 8300
public class GClass3936
{
	// Token: 0x17002AAB RID: 10923
	// (get) Token: 0x0601023D RID: 66109 RVA: 0x002277D9 File Offset: 0x002259D9
	public bool IsChanged
	{
		get
		{
			return this.Gclass3937_1 != null && !this.method_0().Equals(this.Gclass3937_1);
		}
	}

	// Token: 0x17002AAC RID: 10924
	// (get) Token: 0x0601023E RID: 66110 RVA: 0x002277F9 File Offset: 0x002259F9
	public string String_0
	{
		get
		{
			if (this.Side != EPlayerSide.Savage)
			{
				return "BindCommands";
			}
			return "ScavBindCommands";
		}
	}

	// Token: 0x0601023F RID: 66111 RVA: 0x0022780F File Offset: 0x00225A0F
	public GClass3936(bool autoSave, EPlayerSide side)
	{
		this.Side = side;
		this.Bool_0 = autoSave;
	}

	// Token: 0x06010240 RID: 66112 RVA: 0x00227825 File Offset: 0x00225A25
	public GClass3937 GetCommands()
	{
		if (this.Gclass3937_1 != null)
		{
			return this.Gclass3937_1;
		}
		this.Gclass3937_1 = this.method_0().Clone();
		return this.Gclass3937_1;
	}

	// Token: 0x06010241 RID: 66113 RVA: 0x0022784D File Offset: 0x00225A4D
	public void SetChanges(GClass3937 gesturesCommands)
	{
		if (gesturesCommands == null)
		{
			return;
		}
		this.Gclass3937_1 = gesturesCommands;
		if (this.Bool_0)
		{
			this.Save();
		}
	}

	// Token: 0x06010242 RID: 66114 RVA: 0x00227868 File Offset: 0x00225A68
	public void Reset()
	{
		this.Gclass3937_1 = GClass3936.smethod_0();
	}

	// Token: 0x06010243 RID: 66115 RVA: 0x00227875 File Offset: 0x00225A75
	public void Rollback()
	{
		this.Gclass3937_1 = null;
	}

	// Token: 0x06010244 RID: 66116 RVA: 0x0022787E File Offset: 0x00225A7E
	public void Save()
	{
		if (this.Gclass3937_1 == null)
		{
			return;
		}
		this.Gclass3937_0 = this.Gclass3937_1.Clone();
		PlayerPrefHelperClass.SetString(this.String_0, this.Gclass3937_0.ToJson(Array.Empty<JsonConverter>()));
	}

	// Token: 0x06010245 RID: 66117 RVA: 0x002278B5 File Offset: 0x00225AB5
	public static GClass3937 smethod_0()
	{
		return new GClass3937
		{
			{
				ECommand.F1,
				104
			}
		};
	}

	// Token: 0x06010246 RID: 66118 RVA: 0x00615D50 File Offset: 0x00613F50
	public GClass3937 method_0()
	{
		if (this.Gclass3937_0 == null)
		{
			string @string = PlayerPrefs.GetString(this.String_0);
			this.Gclass3937_0 = (@string.ParseJsonTo(Array.Empty<JsonConverter>()) ?? GClass3936.smethod_0());
		}
		return this.Gclass3937_0;
	}

	// Token: 0x0400C666 RID: 50790
	[NonSerialized]
	public const string String_0_1 = "BindCommands";

	// Token: 0x0400C667 RID: 50791
	[NonSerialized]
	public const string String_1 = "ScavBindCommands";

	// Token: 0x0400C668 RID: 50792
	public readonly EPlayerSide Side;

	// Token: 0x0400C669 RID: 50793
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400C66A RID: 50794
	[NonSerialized]
	public GClass3937 Gclass3937_0;

	// Token: 0x0400C66B RID: 50795
	[NonSerialized]
	public GClass3937 Gclass3937_1;
}
