using System;
using System.Runtime.CompilerServices;

// Token: 0x02001D28 RID: 7464
public abstract class GClass3721 : IDisposable
{
	// Token: 0x17002779 RID: 10105
	// (get) Token: 0x0600E4A1 RID: 58529 RVA: 0x0020FFA3 File Offset: 0x0020E1A3
	// (set) Token: 0x0600E4A2 RID: 58530 RVA: 0x0020FFAB File Offset: 0x0020E1AB
	public ExfiltrationControllerClass ExfiltrationControllerClass { get; set; }

	// Token: 0x0600E4A3 RID: 58531 RVA: 0x0020FFB4 File Offset: 0x0020E1B4
	public GClass3721(ExfiltrationControllerClass exfiltrationController)
	{
		this.ExfiltrationControllerClass = exfiltrationController;
	}

	// Token: 0x0600E4A4 RID: 58532 RVA: 0x0020FFC3 File Offset: 0x0020E1C3
	public virtual void Dispose()
	{
	}

	// Token: 0x0400ACB3 RID: 44211
	[CompilerGenerated]
	[NonSerialized]
	public ExfiltrationControllerClass ExfiltrationControllerClass_1;
}
