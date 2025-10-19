using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using GPUInstancer;
using Sirenix.OdinInspector;
using UnityEngine;

// Token: 0x020007D6 RID: 2006
public class SeasonsMaterialsSlice : SerializedMonoBehaviour, GInterface43
{
	// Token: 0x17000A4E RID: 2638
	// (get) Token: 0x06004274 RID: 17012 RVA: 0x001A3E22 File Offset: 0x001A2022
	public static LoggerClass LoggerClass
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x06004275 RID: 17013 RVA: 0x00375A2C File Offset: 0x00373C2C
	public void Start()
	{
		SeasonsMaterialsFixer instance = MonoBehaviourSingleton<SeasonsMaterialsFixer>.Instance;
		if (instance != null)
		{
			instance.Add(this);
			return;
		}
		SeasonsMaterialsSlice.LoggerClass.LogError("Can't find SeasonsMaterialsFixer.Instance", Array.Empty<object>());
	}

	// Token: 0x06004276 RID: 17014 RVA: 0x00375A64 File Offset: 0x00373C64
	public void OnDestroy()
	{
		SeasonsMaterialsFixer instance = MonoBehaviourSingleton<SeasonsMaterialsFixer>.Instance;
		if (instance != null)
		{
			instance.Remove(this);
		}
	}

	// Token: 0x06004277 RID: 17015 RVA: 0x00375A88 File Offset: 0x00373C88
	public Task LoadSummer()
	{
		SeasonsMaterialsSlice.Struct138 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.seasonsMaterialsSlice_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<SeasonsMaterialsSlice.Struct138>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06004278 RID: 17016 RVA: 0x00375ACC File Offset: 0x00373CCC
	public Task LoadWinter()
	{
		SeasonsMaterialsSlice.Struct139 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.seasonsMaterialsSlice_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<SeasonsMaterialsSlice.Struct139>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06004279 RID: 17017 RVA: 0x00375B10 File Offset: 0x00373D10
	public Task LoadSpring()
	{
		SeasonsMaterialsSlice.Struct136 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.seasonsMaterialsSlice_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<SeasonsMaterialsSlice.Struct136>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600427A RID: 17018 RVA: 0x00375B54 File Offset: 0x00373D54
	public Task LoadSpringEarly()
	{
		SeasonsMaterialsSlice.Struct137 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.seasonsMaterialsSlice_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<SeasonsMaterialsSlice.Struct137>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600427B RID: 17019 RVA: 0x00375B98 File Offset: 0x00373D98
	public Task LoadAutumn()
	{
		SeasonsMaterialsSlice.Struct134 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.seasonsMaterialsSlice_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<SeasonsMaterialsSlice.Struct134>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600427C RID: 17020 RVA: 0x00375BDC File Offset: 0x00373DDC
	public Task LoadAutumnLate()
	{
		SeasonsMaterialsSlice.Struct135 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.seasonsMaterialsSlice_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<SeasonsMaterialsSlice.Struct135>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600427D RID: 17021 RVA: 0x00375C20 File Offset: 0x00373E20
	public void Fix()
	{
		SeasonsMaterialsSlice.LoggerClass.LogTrace("SeasonsMaterialsSlice name:" + base.name + " fix begin", new object[]
		{
			this
		});
		if (this._group != null)
		{
			this._group.Fix();
		}
		else
		{
			SeasonsMaterialsSlice.LoggerClass.LogError("_group is null", new object[]
			{
				this
			});
		}
		if (this._manager != null)
		{
			GClass1257.UpdateDetailInstances(this._manager, true);
			GClass1257.UpdateTerrainNormalMapDetailInstance(this._manager);
			this._manager.InitializeRuntimeDataAndBuffers(true);
			SeasonsMaterialsSlice.LoggerClass.LogTrace("GPUInstancerDetailManager fixed", new object[]
			{
				this._manager
			});
		}
		else
		{
			SeasonsMaterialsSlice.LoggerClass.LogError("GPUInstancerDetailManager is null", new object[]
			{
				this
			});
		}
		SeasonsMaterialsSlice.LoggerClass.LogTrace("SeasonsMaterialsSlice name:" + base.name + " fix complete", new object[]
		{
			this
		});
	}

	// Token: 0x0600427E RID: 17022 RVA: 0x001A3E29 File Offset: 0x001A2029
	public void Unload()
	{
		if (this._group != null)
		{
			this._group.Unload();
			return;
		}
		SeasonsMaterialsSlice.LoggerClass.LogError("_group is null", new object[]
		{
			this
		});
	}

	// Token: 0x040035F5 RID: 13813
	[SerializeField]
	public SeasonsMaterialsGroup _group;

	// Token: 0x040035F6 RID: 13814
	[SerializeField]
	public GPUInstancerDetailManager _manager;
}
