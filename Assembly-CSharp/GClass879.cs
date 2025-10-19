using System;
using UnityEngine;

// Token: 0x020006F2 RID: 1778
public abstract class GClass879
{
	// Token: 0x02002448 RID: 9288
	public interface GInterface33
	{
		// Token: 0x17002D39 RID: 11577
		// (get) Token: 0x060113CD RID: 70605
		// (set) Token: 0x060113CE RID: 70606
		Vector3 HandleSized { get; set; }
	}

	// Token: 0x02002449 RID: 9289
	public class GClass880<T, U> where T : Behaviour, GClass879.GInterface33 where U : struct
	{
	}
}
