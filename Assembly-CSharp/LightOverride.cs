using System;
using UnityEngine;

// Token: 0x0200085C RID: 2140
public abstract class LightOverride : MonoBehaviour
{
	// Token: 0x17000A80 RID: 2688
	// (get) Token: 0x06004514 RID: 17684 RVA: 0x00380E60 File Offset: 0x0037F060
	// (set) Token: 0x06004515 RID: 17685 RVA: 0x001A5A1B File Offset: 0x001A3C1B
	public bool isOn
	{
		get
		{
			if (!base.isActiveAndEnabled)
			{
				return false;
			}
			this.method_0();
			switch (this.type_0)
			{
			case LightOverride.Type.Point:
				return this.light_0.enabled || this.GetForceOn();
			case LightOverride.Type.Tube:
				return this.tubeLight_0.enabled || this.GetForceOn();
			case LightOverride.Type.Area:
				return this.areaLight_0.enabled || this.GetForceOn();
			case LightOverride.Type.Directional:
				return this.light_0.enabled || this.GetForceOn();
			default:
				return false;
			}
		}
		set
		{
		}
	}

	// Token: 0x17000A81 RID: 2689
	// (get) Token: 0x06004516 RID: 17686 RVA: 0x001A5A1D File Offset: 0x001A3C1D
	// (set) Token: 0x06004517 RID: 17687 RVA: 0x001A5A2B File Offset: 0x001A3C2B
	public Light light
	{
		get
		{
			this.method_0();
			return this.light_0;
		}
		set
		{
		}
	}

	// Token: 0x17000A82 RID: 2690
	// (get) Token: 0x06004518 RID: 17688 RVA: 0x001A5A2D File Offset: 0x001A3C2D
	// (set) Token: 0x06004519 RID: 17689 RVA: 0x001A5A3B File Offset: 0x001A3C3B
	public TubeLight tubeLight
	{
		get
		{
			this.method_0();
			return this.tubeLight_0;
		}
		set
		{
		}
	}

	// Token: 0x17000A83 RID: 2691
	// (get) Token: 0x0600451A RID: 17690 RVA: 0x001A5A3D File Offset: 0x001A3C3D
	// (set) Token: 0x0600451B RID: 17691 RVA: 0x001A5A4B File Offset: 0x001A3C4B
	public AreaLight areaLight
	{
		get
		{
			this.method_0();
			return this.areaLight_0;
		}
		set
		{
		}
	}

	// Token: 0x17000A84 RID: 2692
	// (get) Token: 0x0600451C RID: 17692 RVA: 0x001A5A4D File Offset: 0x001A3C4D
	// (set) Token: 0x0600451D RID: 17693 RVA: 0x001A5A5B File Offset: 0x001A3C5B
	public LightOverride.Type type
	{
		get
		{
			this.method_0();
			return this.type_0;
		}
		set
		{
		}
	}

	// Token: 0x0600451E RID: 17694 RVA: 0x001A5A5D File Offset: 0x001A3C5D
	public void Update()
	{
	}

	// Token: 0x0600451F RID: 17695
	public abstract bool GetForceOn();

	// Token: 0x06004520 RID: 17696 RVA: 0x00380EF8 File Offset: 0x0037F0F8
	public void method_0()
	{
		if (this.bool_0)
		{
			return;
		}
		if ((this.light_0 = base.GetComponent<Light>()) != null)
		{
			LightType type = this.light_0.type;
			if (type != LightType.Directional)
			{
				if (type == LightType.Point)
				{
					this.type_0 = LightOverride.Type.Point;
				}
				else
				{
					this.type_0 = LightOverride.Type.None;
				}
			}
			else
			{
				this.type_0 = LightOverride.Type.Directional;
			}
		}
		else if ((this.tubeLight_0 = base.GetComponent<TubeLight>()) != null)
		{
			this.type_0 = LightOverride.Type.Tube;
		}
		else if ((this.areaLight_0 = base.GetComponent<AreaLight>()) != null)
		{
			this.type_0 = LightOverride.Type.Area;
		}
		this.bool_0 = true;
	}

	// Token: 0x06004521 RID: 17697 RVA: 0x001A5A5F File Offset: 0x001A3C5F
	public LightOverride()
	{
	}

	// Token: 0x040038E4 RID: 14564
	[Header("Overrides")]
	public float m_IntensityMult = 1f;

	// Token: 0x040038E5 RID: 14565
	[GAttribute13(0f)]
	public float m_RangeMult = 1f;

	// Token: 0x040038E6 RID: 14566
	private LightOverride.Type type_0;

	// Token: 0x040038E7 RID: 14567
	private bool bool_0;

	// Token: 0x040038E8 RID: 14568
	private Light light_0;

	// Token: 0x040038E9 RID: 14569
	private TubeLight tubeLight_0;

	// Token: 0x040038EA RID: 14570
	private AreaLight areaLight_0;

	// Token: 0x02002534 RID: 9524
	public enum Type
	{
		// Token: 0x0400DB73 RID: 56179
		None,
		// Token: 0x0400DB74 RID: 56180
		Point,
		// Token: 0x0400DB75 RID: 56181
		Tube,
		// Token: 0x0400DB76 RID: 56182
		Area,
		// Token: 0x0400DB77 RID: 56183
		Directional
	}
}
