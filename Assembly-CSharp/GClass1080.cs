using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Token: 0x02000A2D RID: 2605
public class GClass1080<T> where T : GClass1081<T>, new()
{
	// Token: 0x17000C44 RID: 3140
	// (get) Token: 0x0600547E RID: 21630 RVA: 0x001B082F File Offset: 0x001AEA2F
	public string Name { get; }

	// Token: 0x0600547F RID: 21631 RVA: 0x001B0837 File Offset: 0x001AEA37
	public GClass1080(string name, GInterface64 provider)
	{
		this.Ginterface64_0 = provider;
		this.Name = name;
	}

	// Token: 0x06005480 RID: 21632 RVA: 0x001B084D File Offset: 0x001AEA4D
	public Task<T> Load(T settingsGroup)
	{
		return this.Ginterface64_0.Load<T>(settingsGroup);
	}

	// Token: 0x06005481 RID: 21633 RVA: 0x001B085B File Offset: 0x001AEA5B
	public Task Save(T settingsGroup)
	{
		return this.Ginterface64_0.Save<T>(settingsGroup);
	}

	// Token: 0x04004AAB RID: 19115
	[NonSerialized]
	public GInterface64 Ginterface64_0;

	// Token: 0x04004AAC RID: 19116
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;
}
