using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

// Token: 0x020015A4 RID: 5540
public abstract class GClass2643
{
	// Token: 0x0600AF33 RID: 44851 RVA: 0x0050EDB8 File Offset: 0x0050CFB8
	public static string PrepareFilePrefixForCameraBookmarksFormat(string filePrefixRaw)
	{
		int num = filePrefixRaw.LastIndexOf('/');
		num = Mathf.Max(filePrefixRaw.LastIndexOf('\\'), num);
		if (num < 0)
		{
			return filePrefixRaw.Replace("_", string.Empty);
		}
		string text = filePrefixRaw.Substring(num + 1);
		text = text.Replace("_", string.Empty);
		return filePrefixRaw.Substring(0, num + 1) + text;
	}

	// Token: 0x0600AF34 RID: 44852 RVA: 0x0050EE20 File Offset: 0x0050D020
	public static Task Capture(string filePrefix, float waypointIndex)
	{
		GClass2643.Struct799 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.filePrefix = filePrefix;
		@struct.waypointIndex = waypointIndex;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2643.Struct799>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x04008DE8 RID: 36328
	[NonSerialized]
	public static FieldInfo FieldInfo_0 = typeof(Path).GetField("MAX_PATH", BindingFlags.Static | BindingFlags.NonPublic);

	// Token: 0x04008DE9 RID: 36329
	[NonSerialized]
	public static int Int_0 = (int)GClass2643.FieldInfo_0.GetValue(null);
}
