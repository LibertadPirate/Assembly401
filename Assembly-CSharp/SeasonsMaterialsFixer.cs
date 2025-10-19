using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x020007D0 RID: 2000
public class SeasonsMaterialsFixer : MonoBehaviourSingleton<SeasonsMaterialsFixer>
{
	// Token: 0x17000A49 RID: 2633
	// (get) Token: 0x06004231 RID: 16945 RVA: 0x001A3A47 File Offset: 0x001A1C47
	public static LoggerClass LoggerClass
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x06004232 RID: 16946 RVA: 0x001A3A4E File Offset: 0x001A1C4E
	public override void Awake()
	{
		this.seasonsMaterialsGroup_0 = SeasonsMaterialsGroup.Create("RuntimeGroup");
		base.Awake();
	}

	// Token: 0x06004233 RID: 16947 RVA: 0x00375234 File Offset: 0x00373434
	public void Add(GInterface43 material)
	{
		if (this.seasonsMaterialsGroup_0 != null)
		{
			SeasonsMaterialsFixer.LoggerClass.LogTrace("SeasonsMaterialsFixer add", Array.Empty<object>());
			this.seasonsMaterialsGroup_0.Materials.Add(material);
			return;
		}
		SeasonsMaterialsFixer.LoggerClass.LogTrace("ISeasonsMaterial.Fix()", Array.Empty<object>());
		material.Fix();
	}

	// Token: 0x06004234 RID: 16948 RVA: 0x001A3A66 File Offset: 0x001A1C66
	public void Remove(GInterface43 material)
	{
		if (this.seasonsMaterialsGroup_0 != null)
		{
			this.seasonsMaterialsGroup_0.Materials.Remove(material);
		}
	}

	// Token: 0x06004235 RID: 16949 RVA: 0x00375290 File Offset: 0x00373490
	public Task method_0()
	{
		Task task = (this._materialsMap != null) ? this._materialsMap.LoadSummer() : Task.CompletedTask;
		Task task2 = (this.seasonsMaterialsGroup_0 != null) ? this.seasonsMaterialsGroup_0.LoadSummer() : Task.CompletedTask;
		return Task.WhenAll(new Task[]
		{
			task,
			task2
		});
	}

	// Token: 0x06004236 RID: 16950 RVA: 0x003752F4 File Offset: 0x003734F4
	public Task method_1()
	{
		Task task = (this._materialsMap != null) ? this._materialsMap.LoadWinter() : Task.CompletedTask;
		Task task2 = (this.seasonsMaterialsGroup_0 != null) ? this.seasonsMaterialsGroup_0.LoadWinter() : Task.CompletedTask;
		return Task.WhenAll(new Task[]
		{
			task,
			task2
		});
	}

	// Token: 0x06004237 RID: 16951 RVA: 0x00375358 File Offset: 0x00373558
	public Task method_2()
	{
		Task task = (this._materialsMap != null) ? this._materialsMap.LoadSpringEarly() : Task.CompletedTask;
		Task task2 = (this.seasonsMaterialsGroup_0 != null) ? this.seasonsMaterialsGroup_0.LoadSpringEarly() : Task.CompletedTask;
		return Task.WhenAll(new Task[]
		{
			task,
			task2
		});
	}

	// Token: 0x06004238 RID: 16952 RVA: 0x003753BC File Offset: 0x003735BC
	public Task method_3()
	{
		Task task = (this._materialsMap != null) ? this._materialsMap.LoadSpring() : Task.CompletedTask;
		Task task2 = (this.seasonsMaterialsGroup_0 != null) ? this.seasonsMaterialsGroup_0.LoadSpring() : Task.CompletedTask;
		return Task.WhenAll(new Task[]
		{
			task,
			task2
		});
	}

	// Token: 0x06004239 RID: 16953 RVA: 0x00375420 File Offset: 0x00373620
	public Task method_4()
	{
		Task task = (this._materialsMap != null) ? this._materialsMap.LoadAutumn() : Task.CompletedTask;
		Task task2 = (this.seasonsMaterialsGroup_0 != null) ? this.seasonsMaterialsGroup_0.LoadAutumn() : Task.CompletedTask;
		return Task.WhenAll(new Task[]
		{
			task,
			task2
		});
	}

	// Token: 0x0600423A RID: 16954 RVA: 0x00375484 File Offset: 0x00373684
	public Task method_5()
	{
		Task task = (this._materialsMap != null) ? this._materialsMap.LoadAutumnLate() : Task.CompletedTask;
		Task task2 = (this.seasonsMaterialsGroup_0 != null) ? this.seasonsMaterialsGroup_0.LoadAutumnLate() : Task.CompletedTask;
		return Task.WhenAll(new Task[]
		{
			task,
			task2
		});
	}

	// Token: 0x0600423B RID: 16955 RVA: 0x003754E8 File Offset: 0x003736E8
	public void FixMaterials()
	{
		SeasonsMaterialsFixer.LoggerClass.LogTrace("FixMaterials() begin", Array.Empty<object>());
		if (this._materialsMap != null)
		{
			this._materialsMap.Fix();
		}
		else
		{
			SeasonsMaterialsFixer.LoggerClass.LogError("_materialsMap is null", new object[]
			{
				this
			});
		}
		SeasonsMaterialsGroup seasonsMaterialsGroup = Interlocked.Exchange<SeasonsMaterialsGroup>(ref this.seasonsMaterialsGroup_0, null);
		if (seasonsMaterialsGroup != null)
		{
			seasonsMaterialsGroup.Fix();
		}
		else
		{
			SeasonsMaterialsFixer.LoggerClass.LogError("group is null", Array.Empty<object>());
		}
		SeasonsMaterialsFixer.LoggerClass.LogTrace("FixMaterials() complete", Array.Empty<object>());
	}

	// Token: 0x0600423C RID: 16956 RVA: 0x001A3A88 File Offset: 0x001A1C88
	public void Unload()
	{
		if (this._materialsMap != null)
		{
			this._materialsMap.Unload();
		}
		if (this.seasonsMaterialsGroup_0 != null)
		{
			this.seasonsMaterialsGroup_0.Unload();
		}
	}

	// Token: 0x040035ED RID: 13805
	[FormerlySerializedAs("WinterMaterials")]
	[SerializeField]
	private SeasonsMaterialsMap _materialsMap;

	// Token: 0x040035EE RID: 13806
	private SeasonsMaterialsGroup seasonsMaterialsGroup_0;
}
