using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x0200012B RID: 299
public class PlaceForCheck
{
	// Token: 0x1700020D RID: 525
	// (get) Token: 0x060007DE RID: 2014 RVA: 0x0017A861 File Offset: 0x00178A61
	public CustomNavigationPoint Point { get; }

	// Token: 0x1700020E RID: 526
	// (get) Token: 0x060007DF RID: 2015 RVA: 0x0017A869 File Offset: 0x00178A69
	// (set) Token: 0x060007E0 RID: 2016 RVA: 0x0017A871 File Offset: 0x00178A71
	public PlaceForCheckType Type { get; set; }

	// Token: 0x1700020F RID: 527
	// (get) Token: 0x060007E1 RID: 2017 RVA: 0x0017A87A File Offset: 0x00178A7A
	// (set) Token: 0x060007E2 RID: 2018 RVA: 0x0017A882 File Offset: 0x00178A82
	public float CreatedTime { get; set; }

	// Token: 0x17000210 RID: 528
	// (get) Token: 0x060007E3 RID: 2019 RVA: 0x0017A88B File Offset: 0x00178A8B
	// (set) Token: 0x060007E4 RID: 2020 RVA: 0x0017A893 File Offset: 0x00178A93
	public float DieTime { get; set; }

	// Token: 0x17000211 RID: 529
	// (get) Token: 0x060007E5 RID: 2021 RVA: 0x0017A89C File Offset: 0x00178A9C
	public bool IsDanger
	{
		get
		{
			return this.Type == PlaceForCheckType.danger;
		}
	}

	// Token: 0x17000212 RID: 530
	// (get) Token: 0x060007E6 RID: 2022 RVA: 0x0017A8A7 File Offset: 0x00178AA7
	public Vector3 Position
	{
		get
		{
			if (this.Point != null)
			{
				return this.Point.Position;
			}
			return this.BasePoint;
		}
	}

	// Token: 0x17000213 RID: 531
	// (get) Token: 0x060007E7 RID: 2023 RVA: 0x0017A8C3 File Offset: 0x00178AC3
	// (set) Token: 0x060007E8 RID: 2024 RVA: 0x0017A8CB File Offset: 0x00178ACB
	public bool IsCome
	{
		get
		{
			return this.IsCome_1;
		}
		set
		{
			this.IsCome_1 = value;
			if (this.IsCome_1 && this.IsDanger)
			{
				this.method_2();
			}
		}
	}

	// Token: 0x17000214 RID: 532
	// (get) Token: 0x060007E9 RID: 2025 RVA: 0x0017A8EA File Offset: 0x00178AEA
	public int EnvironmentId
	{
		get
		{
			return this._environmentId;
		}
	}

	// Token: 0x060007EA RID: 2026 RVA: 0x002864D0 File Offset: 0x002846D0
	public PlaceForCheck(CustomNavigationPoint Point, Vector3 basePoint, PlaceForCheckType type)
	{
		this.Point = Point;
		this.BasePoint = basePoint;
		this.method_1(type);
		this.method_0();
	}

	// Token: 0x060007EB RID: 2027 RVA: 0x0017A8F2 File Offset: 0x00178AF2
	public PlaceForCheck(Vector3 Point, PlaceForCheckType type)
	{
		this.BasePoint = Point;
		this.method_1(type);
		this.method_0();
	}

	// Token: 0x060007EC RID: 2028 RVA: 0x0017A92C File Offset: 0x00178B2C
	public void method_0()
	{
		if (EnvironmentManagerBase.Instance)
		{
			this._environmentId = EnvironmentManagerBase.Instance.TryFindEnvironmentIdByPos(this.BasePoint);
		}
	}

	// Token: 0x060007ED RID: 2029 RVA: 0x0028651C File Offset: 0x0028471C
	public bool IsThisPointClose(Vector3 testPoint)
	{
		return (testPoint - this.BasePoint).magnitude < LocalBotSettingsProviderClass.Core.CLOSE_POINTS;
	}

	// Token: 0x060007EE RID: 2030 RVA: 0x0017A950 File Offset: 0x00178B50
	public void PointLookComplete(int index)
	{
		this.IsPointChecked.Add(index);
	}

	// Token: 0x060007EF RID: 2031 RVA: 0x0028654C File Offset: 0x0028474C
	public int GetPointToLook(out Vector3? point)
	{
		int i;
		for (i = 0; i < this.Points2look.Count; i++)
		{
			if (!this.IsPointChecked.Contains(i))
			{
				point = new Vector3?(this.Points2look[i]);
				return i;
			}
		}
		point = null;
		return i;
	}

	// Token: 0x060007F0 RID: 2032 RVA: 0x0017A95E File Offset: 0x00178B5E
	public bool IsOld()
	{
		return this.DieTime < Time.time;
	}

	// Token: 0x060007F1 RID: 2033 RVA: 0x002865A0 File Offset: 0x002847A0
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			"Pos:",
			this.Position.ToString(),
			" Type:",
			this.Type.ToString(),
			"  IsCome:",
			this.IsCome_1.ToString()
		});
	}

	// Token: 0x060007F2 RID: 2034 RVA: 0x0028660C File Offset: 0x0028480C
	public void method_1(PlaceForCheckType type)
	{
		this.Type = type;
		this.CreatedTime = Time.time;
		float num = this.IsDanger ? LocalBotSettingsProviderClass.Core.DANGER_POINT_LIFE_TIME_SEC : LocalBotSettingsProviderClass.Core.SIMPLE_POINT_LIFE_TIME_SEC;
		this.DieTime = Time.time + num;
	}

	// Token: 0x060007F3 RID: 2035 RVA: 0x00286658 File Offset: 0x00284858
	public void method_2()
	{
		Vector3 normalized = new Vector3(UnityEngine.Random.value, 0f, UnityEngine.Random.value).normalized;
		for (int i = 0; i < LocalBotSettingsProviderClass.Core.COUNT_TURNS; i++)
		{
			Vector3 vector = Quaternion.AngleAxis(360f / (float)LocalBotSettingsProviderClass.Core.COUNT_TURNS * (float)i, Vector3.up) * normalized + this.Position;
			if (!GClass369.HaveWall(this.Position, vector, 4f))
			{
				this.Points2look.Add(vector);
			}
		}
		this.IsPointChecked.Clear();
	}

	// Token: 0x04000714 RID: 1812
	public Vector3 BasePoint;

	// Token: 0x04000715 RID: 1813
	public BotOwner CheckingPlayer;

	// Token: 0x04000716 RID: 1814
	public bool Reacheble = true;

	// Token: 0x04000717 RID: 1815
	[NonSerialized]
	public bool IsCome_1;

	// Token: 0x04000718 RID: 1816
	[NonSerialized]
	public List<Vector3> Points2look = new List<Vector3>(3);

	// Token: 0x04000719 RID: 1817
	[NonSerialized]
	public List<int> IsPointChecked = new List<int>();

	// Token: 0x0400071E RID: 1822
	public int _environmentId;
}
