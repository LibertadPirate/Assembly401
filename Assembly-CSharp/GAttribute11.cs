using System;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000833 RID: 2099
[AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = true)]
public class GAttribute11 : PropertyAttribute
{
	// Token: 0x0600443D RID: 17469 RVA: 0x0037BEA8 File Offset: 0x0037A0A8
	public GAttribute11(string text)
	{
		this.Text = text;
		int num = text.Count(new Func<char, bool>(GAttribute11.Class592.class592_0.method_0)) + 1;
		this.Height = 7f + (float)num * 11f;
		this.Height = Math.Max(this.Height, 38f);
	}

	// Token: 0x0400380F RID: 14351
	public readonly string Text;

	// Token: 0x04003810 RID: 14352
	public readonly float Height;

	// Token: 0x0200251A RID: 9498
	[CompilerGenerated]
	[Serializable]
	public class Class592
	{
		// Token: 0x06011646 RID: 71238 RVA: 0x00234B9C File Offset: 0x00232D9C
		public bool method_0(char c)
		{
			return c == '\n';
		}

		// Token: 0x0400DAEE RID: 56046
		public static readonly GAttribute11.Class592 class592_0 = new GAttribute11.Class592();

		// Token: 0x0400DAEF RID: 56047
		public static Func<char, bool> func_0;
	}
}
