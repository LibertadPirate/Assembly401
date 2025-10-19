using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200070F RID: 1807
public class GClass882
{
	// Token: 0x17000977 RID: 2423
	// (get) Token: 0x06003B84 RID: 15236 RVA: 0x0019EF5A File Offset: 0x0019D15A
	public static GClass882 GClass882_0
	{
		get
		{
			GClass882 result;
			if ((result = GClass882.Gclass882_0) == null)
			{
				result = (GClass882.Gclass882_0 = new GClass882());
			}
			return result;
		}
	}

	// Token: 0x06003B85 RID: 15237 RVA: 0x0035EA48 File Offset: 0x0035CC48
	public void method_0(MonoBehaviour sender, ErrorCode code = ErrorCode.InitOperationError, string message = null, IEnumerator enumerator = null)
	{
		GClass882.Class506 @class = new GClass882.Class506();
		@class.sender = sender;
		@class.enumerator = enumerator;
		string text = string.Format(GClass882.String_1, (int)code, code, " In class: " + @class.sender.GetType().Name + message);
		Debug.LogWarning(text);
		this.List_0.Add(text);
		if (code != ErrorCode.InitOperationError)
		{
			if (code - ErrorCode.SceneLoadFailed <= 1)
			{
				@class.sender.StopAllCoroutines();
				@class.sender.StartCoroutine(this.method_2(5f, new Action(@class.method_0)));
			}
		}
		else
		{
			this.method_3();
		}
		this.method_1();
	}

	// Token: 0x06003B86 RID: 15238 RVA: 0x0035EAF4 File Offset: 0x0035CCF4
	public void method_1()
	{
		string path = GClass882.String_0 + "\\log_" + EFTDateTimeClass.Now.ToString("dd.MM.yy") + ".txt";
		if (!Directory.Exists(GClass882.String_0))
		{
			Directory.CreateDirectory(GClass882.String_0);
		}
		if (File.Exists(path))
		{
			foreach (string item in File.ReadAllLines(path))
			{
				this.List_0.Add(item);
			}
		}
		File.WriteAllLines(path, this.List_0.ToArray());
	}

	// Token: 0x06003B87 RID: 15239 RVA: 0x0019EF70 File Offset: 0x0019D170
	public IEnumerator method_2(float time, Action callback)
	{
		GClass882.Class507 @class = new GClass882.Class507(0);
		@class.gclass882_0 = this;
		@class.time = time;
		@class.callback = callback;
		return @class;
	}

	// Token: 0x06003B88 RID: 15240 RVA: 0x0019EF8D File Offset: 0x0019D18D
	public void method_3()
	{
		Debug.LogError(GClass882.String_3);
		this.List_0.Add(GClass882.String_3);
		Application.Quit();
	}

	// Token: 0x040030F2 RID: 12530
	[NonSerialized]
	public static string String_0 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "EFTOutput");

	// Token: 0x040030F3 RID: 12531
	[NonSerialized]
	public static string String_1 = "Error code {0}: {1}. {2}";

	// Token: 0x040030F4 RID: 12532
	[NonSerialized]
	public static string String_2 = "Performing pause. Lasts {0} seconds.";

	// Token: 0x040030F5 RID: 12533
	[NonSerialized]
	public static string String_3 = "Critical error. Application will be closed";

	// Token: 0x040030F6 RID: 12534
	[NonSerialized]
	public static GClass882 Gclass882_0;

	// Token: 0x040030F7 RID: 12535
	[NonSerialized]
	public List<string> List_0 = new List<string>();

	// Token: 0x02002461 RID: 9313
	[CompilerGenerated]
	public class Class506
	{
		// Token: 0x060113E7 RID: 70631 RVA: 0x00233455 File Offset: 0x00231655
		public void method_0()
		{
			this.sender.StartCoroutine(this.enumerator);
		}

		// Token: 0x0400D783 RID: 55171
		public MonoBehaviour sender;

		// Token: 0x0400D784 RID: 55172
		public IEnumerator enumerator;
	}
}
