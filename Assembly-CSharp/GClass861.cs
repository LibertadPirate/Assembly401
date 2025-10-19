using System;
using NLog;
using UnityEngine;

// Token: 0x020006C1 RID: 1729
public abstract class GClass861
{
	// Token: 0x06003972 RID: 14706 RVA: 0x0019D644 File Offset: 0x0019B844
	public static UnityEngine.Object Load(string path)
	{
		GClass861.Class390_0.LogInfo("Resources.Load Object: {0}", new object[]
		{
			path
		});
		return Resources.Load(path);
	}

	// Token: 0x06003973 RID: 14707 RVA: 0x0019D665 File Offset: 0x0019B865
	public static T Load<T>(string path) where T : UnityEngine.Object
	{
		GClass861.Class390_0.LogInfo("Resources.Load<{0}> : {1}", new object[]
		{
			typeof(T),
			path
		});
		return Resources.Load<T>(path);
	}

	// Token: 0x04002E13 RID: 11795
	[NonSerialized]
	public static GClass861.Class390 Class390_0 = new GClass861.Class390(LoggerMode.Add);

	// Token: 0x0200242F RID: 9263
	public class Class390 : LoggerClass
	{
		// Token: 0x0601137B RID: 70523 RVA: 0x00233123 File Offset: 0x00231323
		public Class390(LoggerMode mode) : base(LogManager.GetLogger("assets"), mode, false)
		{
		}
	}
}
