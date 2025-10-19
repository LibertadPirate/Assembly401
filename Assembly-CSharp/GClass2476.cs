using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.Console.Core;

// Token: 0x020014A6 RID: 5286
[ConsoleCommand("wait", "", null, "", new string[]
{
	"w"
})]
public class GClass2476 : AsyncCommand
{
	// Token: 0x17001957 RID: 6487
	// (get) Token: 0x0600A9A4 RID: 43428 RVA: 0x001E8F86 File Offset: 0x001E7186
	public override object[] ArgumentsValue
	{
		get
		{
			return new object[]
			{
				this.Float_0
			};
		}
	}

	// Token: 0x0600A9A5 RID: 43429 RVA: 0x001E8F9C File Offset: 0x001E719C
	public GClass2476(float seconds)
	{
		this.Float_0 = seconds;
	}

	// Token: 0x0600A9A6 RID: 43430 RVA: 0x004FBDB4 File Offset: 0x004F9FB4
	public override Task Execute()
	{
		GClass2476.Struct767 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2476_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2476.Struct767>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x040088D6 RID: 35030
	[NonSerialized]
	public float Float_0;
}
