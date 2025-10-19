using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Sirenix.OdinInspector;
using UnityEngine;

// Token: 0x020007D4 RID: 2004
[CreateAssetMenu(menuName = "Seasons/SeasonsMaterialsGroup")]
[Serializable]
public class SeasonsMaterialsGroup : SerializedScriptableObject, GInterface43
{
	// Token: 0x0600425D RID: 16989 RVA: 0x001A3C17 File Offset: 0x001A1E17
	public static SeasonsMaterialsGroup Create(string name)
	{
		SeasonsMaterialsGroup seasonsMaterialsGroup = ScriptableObject.CreateInstance<SeasonsMaterialsGroup>();
		seasonsMaterialsGroup.name = name;
		seasonsMaterialsGroup.Materials = new List<GInterface43>();
		return seasonsMaterialsGroup;
	}

	// Token: 0x17000A4C RID: 2636
	// (get) Token: 0x0600425E RID: 16990 RVA: 0x001A3C30 File Offset: 0x001A1E30
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x0600425F RID: 16991 RVA: 0x001A3C37 File Offset: 0x001A1E37
	public Task LoadSummer()
	{
		return this.Load((GInterface43 material) => material.LoadSummer());
	}

	// Token: 0x06004260 RID: 16992 RVA: 0x001A3C5E File Offset: 0x001A1E5E
	public Task LoadWinter()
	{
		return this.Load((GInterface43 material) => material.LoadWinter());
	}

	// Token: 0x06004261 RID: 16993 RVA: 0x001A3C85 File Offset: 0x001A1E85
	public Task LoadSpring()
	{
		return this.Load((GInterface43 material) => material.LoadSpring());
	}

	// Token: 0x06004262 RID: 16994 RVA: 0x001A3CAC File Offset: 0x001A1EAC
	public Task LoadSpringEarly()
	{
		return this.Load((GInterface43 material) => material.LoadSpringEarly());
	}

	// Token: 0x06004263 RID: 16995 RVA: 0x001A3CD3 File Offset: 0x001A1ED3
	public Task LoadAutumn()
	{
		return this.Load((GInterface43 material) => material.LoadAutumn());
	}

	// Token: 0x06004264 RID: 16996 RVA: 0x001A3CFA File Offset: 0x001A1EFA
	public Task LoadAutumnLate()
	{
		return this.Load((GInterface43 material) => material.LoadAutumnLate());
	}

	// Token: 0x06004265 RID: 16997 RVA: 0x003755E0 File Offset: 0x003737E0
	public Task Load(Func<GInterface43, Task> load)
	{
		if (this.Materials == null)
		{
			SeasonsMaterialsGroup.Logger.LogError("SeasonsMaterialsGroup:" + base.name + " Materials is null", new object[]
			{
				this
			});
			return Task.CompletedTask;
		}
		Task[] array = new Task[this.Materials.Count];
		for (int i = 0; i < this.Materials.Count; i++)
		{
			GInterface43 ginterface = this.Materials[i];
			if (ginterface != null)
			{
				array[i] = load(ginterface);
			}
			else
			{
				array[i] = Task.CompletedTask;
				SeasonsMaterialsGroup.Logger.LogError(string.Format("Materials[{0} is null]", i), new object[]
				{
					this
				});
			}
		}
		return Task.WhenAll(array);
	}

	// Token: 0x06004266 RID: 16998 RVA: 0x0037569C File Offset: 0x0037389C
	public void Fix()
	{
		if (this.Materials == null)
		{
			SeasonsMaterialsGroup.Logger.LogError("SeasonsMaterialsGroup:" + base.name + " Materials is null", new object[]
			{
				this
			});
			return;
		}
		for (int i = 0; i < this.Materials.Count; i++)
		{
			GInterface43 ginterface = this.Materials[i];
			if (ginterface != null)
			{
				ginterface.Fix();
			}
			else
			{
				SeasonsMaterialsGroup.Logger.LogError(string.Format("Materials[{0} is null]", i), new object[]
				{
					this
				});
			}
		}
		SeasonsMaterialsGroup.Logger.LogTrace(string.Format("Materials group:{0} count:{1} fixed", base.name, this.Materials.Count), new object[]
		{
			this
		});
	}

	// Token: 0x06004267 RID: 16999 RVA: 0x00375764 File Offset: 0x00373964
	public void Unload()
	{
		if (this.Materials == null)
		{
			SeasonsMaterialsGroup.Logger.LogError("SeasonsMaterialsGroup:" + base.name + " Materials is null", new object[]
			{
				this
			});
			return;
		}
		for (int i = 0; i < this.Materials.Count; i++)
		{
			GInterface43 ginterface = this.Materials[i];
			if (ginterface != null)
			{
				ginterface.Unload();
			}
			else
			{
				SeasonsMaterialsGroup.Logger.LogError(string.Format("Materials[{0} is null]", i), new object[]
				{
					this
				});
			}
		}
	}

	// Token: 0x040035F3 RID: 13811
	public List<GInterface43> Materials;

	// Token: 0x020024F5 RID: 9461
	[CompilerGenerated]
	[Serializable]
	public class Class576
	{
		// Token: 0x060115E0 RID: 71136 RVA: 0x00234789 File Offset: 0x00232989
		public Task <LoadSummer>b__4_0(GInterface43 material)
		{
			return material.LoadSummer();
		}

		// Token: 0x060115E1 RID: 71137 RVA: 0x00234791 File Offset: 0x00232991
		public Task <LoadWinter>b__5_0(GInterface43 material)
		{
			return material.LoadWinter();
		}

		// Token: 0x060115E2 RID: 71138 RVA: 0x00234799 File Offset: 0x00232999
		public Task <LoadSpring>b__6_0(GInterface43 material)
		{
			return material.LoadSpring();
		}

		// Token: 0x060115E3 RID: 71139 RVA: 0x002347A1 File Offset: 0x002329A1
		public Task <LoadSpringEarly>b__7_0(GInterface43 material)
		{
			return material.LoadSpringEarly();
		}

		// Token: 0x060115E4 RID: 71140 RVA: 0x002347A9 File Offset: 0x002329A9
		public Task <LoadAutumn>b__8_0(GInterface43 material)
		{
			return material.LoadAutumn();
		}

		// Token: 0x060115E5 RID: 71141 RVA: 0x002347B1 File Offset: 0x002329B1
		public Task <LoadAutumnLate>b__9_0(GInterface43 material)
		{
			return material.LoadAutumnLate();
		}

		// Token: 0x0400DA74 RID: 55924
		public static readonly SeasonsMaterialsGroup.Class576 class576_0 = new SeasonsMaterialsGroup.Class576();

		// Token: 0x0400DA75 RID: 55925
		public static Func<GInterface43, Task> func_0;

		// Token: 0x0400DA76 RID: 55926
		public static Func<GInterface43, Task> func_1;

		// Token: 0x0400DA77 RID: 55927
		public static Func<GInterface43, Task> func_2;

		// Token: 0x0400DA78 RID: 55928
		public static Func<GInterface43, Task> func_3;

		// Token: 0x0400DA79 RID: 55929
		public static Func<GInterface43, Task> func_4;

		// Token: 0x0400DA7A RID: 55930
		public static Func<GInterface43, Task> func_5;
	}
}
