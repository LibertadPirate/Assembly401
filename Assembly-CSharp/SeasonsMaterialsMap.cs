using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

// Token: 0x020007D5 RID: 2005
[CreateAssetMenu(menuName = "Seasons/SeasonsMaterialsMap")]
[Serializable]
public class SeasonsMaterialsMap : ScriptableObject, GInterface43
{
	// Token: 0x17000A4D RID: 2637
	// (get) Token: 0x06004269 RID: 17001 RVA: 0x001A3D29 File Offset: 0x001A1F29
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x0600426A RID: 17002 RVA: 0x001A3D30 File Offset: 0x001A1F30
	public Task LoadSummer()
	{
		return this.Load((GInterface43 material) => material.LoadSummer());
	}

	// Token: 0x0600426B RID: 17003 RVA: 0x001A3D57 File Offset: 0x001A1F57
	public Task LoadWinter()
	{
		return this.Load((GInterface43 material) => material.LoadWinter());
	}

	// Token: 0x0600426C RID: 17004 RVA: 0x001A3D7E File Offset: 0x001A1F7E
	public Task LoadSpring()
	{
		return this.Load((GInterface43 material) => material.LoadSpring());
	}

	// Token: 0x0600426D RID: 17005 RVA: 0x001A3DA5 File Offset: 0x001A1FA5
	public Task LoadSpringEarly()
	{
		return this.Load((GInterface43 material) => material.LoadSpringEarly());
	}

	// Token: 0x0600426E RID: 17006 RVA: 0x001A3DCC File Offset: 0x001A1FCC
	public Task LoadAutumn()
	{
		return this.Load((GInterface43 material) => material.LoadAutumn());
	}

	// Token: 0x0600426F RID: 17007 RVA: 0x001A3DF3 File Offset: 0x001A1FF3
	public Task LoadAutumnLate()
	{
		return this.Load((GInterface43 material) => material.LoadAutumnLate());
	}

	// Token: 0x06004270 RID: 17008 RVA: 0x003757F8 File Offset: 0x003739F8
	public Task Load(Func<GInterface43, Task> load)
	{
		if (this.Groups == null)
		{
			SeasonsMaterialsMap.Logger.LogError("SeasonsMaterialsMap:" + base.name + " Groups is null", new object[]
			{
				this
			});
			return Task.CompletedTask;
		}
		Task[] array = new Task[this.Groups.Length];
		for (int i = 0; i < this.Groups.Length; i++)
		{
			SeasonsMaterialsGroup seasonsMaterialsGroup = this.Groups[i];
			if (seasonsMaterialsGroup != null)
			{
				array[i] = load(seasonsMaterialsGroup);
			}
			else
			{
				array[i] = Task.CompletedTask;
				SeasonsMaterialsMap.Logger.LogError(string.Format("SeasonsMaterialsMap:{0} Group[{1}] is null", base.name, i), new object[]
				{
					this
				});
			}
		}
		return Task.WhenAll(array);
	}

	// Token: 0x06004271 RID: 17009 RVA: 0x003758B4 File Offset: 0x00373AB4
	public void Fix()
	{
		SeasonsMaterialsMap.Logger.LogTrace("SeasonsMaterialsMap:" + base.name + " fix begin", Array.Empty<object>());
		if (this.Groups == null)
		{
			SeasonsMaterialsMap.Logger.LogError("SeasonsMaterialsMap:" + base.name + " Groups is null", new object[]
			{
				this
			});
			return;
		}
		for (int i = 0; i < this.Groups.Length; i++)
		{
			SeasonsMaterialsGroup seasonsMaterialsGroup = this.Groups[i];
			if (seasonsMaterialsGroup != null)
			{
				seasonsMaterialsGroup.Fix();
			}
			else
			{
				SeasonsMaterialsMap.Logger.LogError(string.Format("SeasonsMaterialsMap:{0} Group[{1}] is null", base.name, i), new object[]
				{
					this
				});
			}
		}
		SeasonsMaterialsMap.Logger.LogTrace("SeasonsMaterials:" + base.name + " fix complete", Array.Empty<object>());
	}

	// Token: 0x06004272 RID: 17010 RVA: 0x00375994 File Offset: 0x00373B94
	public void Unload()
	{
		if (this.Groups == null)
		{
			SeasonsMaterialsMap.Logger.LogError("SeasonsMaterialsMap:" + base.name + " Groups is null", new object[]
			{
				this
			});
			return;
		}
		for (int i = 0; i < this.Groups.Length; i++)
		{
			SeasonsMaterialsGroup seasonsMaterialsGroup = this.Groups[i];
			if (seasonsMaterialsGroup != null)
			{
				seasonsMaterialsGroup.Unload();
			}
			else
			{
				SeasonsMaterialsMap.Logger.LogError(string.Format("SeasonsMaterialsMap:{0} Group[{1}] is null", base.name, i), new object[]
				{
					this
				});
			}
		}
	}

	// Token: 0x040035F4 RID: 13812
	public SeasonsMaterialsGroup[] Groups;

	// Token: 0x020024F6 RID: 9462
	[CompilerGenerated]
	[Serializable]
	public class Class577
	{
		// Token: 0x060115E8 RID: 71144 RVA: 0x002347CD File Offset: 0x002329CD
		public Task <LoadSummer>b__3_0(GInterface43 material)
		{
			return material.LoadSummer();
		}

		// Token: 0x060115E9 RID: 71145 RVA: 0x002347D5 File Offset: 0x002329D5
		public Task <LoadWinter>b__4_0(GInterface43 material)
		{
			return material.LoadWinter();
		}

		// Token: 0x060115EA RID: 71146 RVA: 0x002347DD File Offset: 0x002329DD
		public Task <LoadSpring>b__5_0(GInterface43 material)
		{
			return material.LoadSpring();
		}

		// Token: 0x060115EB RID: 71147 RVA: 0x002347E5 File Offset: 0x002329E5
		public Task <LoadSpringEarly>b__6_0(GInterface43 material)
		{
			return material.LoadSpringEarly();
		}

		// Token: 0x060115EC RID: 71148 RVA: 0x002347ED File Offset: 0x002329ED
		public Task <LoadAutumn>b__7_0(GInterface43 material)
		{
			return material.LoadAutumn();
		}

		// Token: 0x060115ED RID: 71149 RVA: 0x002347F5 File Offset: 0x002329F5
		public Task <LoadAutumnLate>b__8_0(GInterface43 material)
		{
			return material.LoadAutumnLate();
		}

		// Token: 0x0400DA7B RID: 55931
		public static readonly SeasonsMaterialsMap.Class577 class577_0 = new SeasonsMaterialsMap.Class577();

		// Token: 0x0400DA7C RID: 55932
		public static Func<GInterface43, Task> func_0;

		// Token: 0x0400DA7D RID: 55933
		public static Func<GInterface43, Task> func_1;

		// Token: 0x0400DA7E RID: 55934
		public static Func<GInterface43, Task> func_2;

		// Token: 0x0400DA7F RID: 55935
		public static Func<GInterface43, Task> func_3;

		// Token: 0x0400DA80 RID: 55936
		public static Func<GInterface43, Task> func_4;

		// Token: 0x0400DA81 RID: 55937
		public static Func<GInterface43, Task> func_5;
	}
}
