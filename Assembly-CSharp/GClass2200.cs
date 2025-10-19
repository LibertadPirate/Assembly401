using System;
using System.Runtime.CompilerServices;
using System.Text;
using EFT;

// Token: 0x02001191 RID: 4497
public class GClass2200
{
	// Token: 0x17001584 RID: 5508
	// (get) Token: 0x06008DB3 RID: 36275 RVA: 0x001D707A File Offset: 0x001D527A
	// (set) Token: 0x06008DB4 RID: 36276 RVA: 0x001D7082 File Offset: 0x001D5282
	public float Amount { get; set; }

	// Token: 0x17001585 RID: 5509
	// (get) Token: 0x06008DB5 RID: 36277 RVA: 0x001D708B File Offset: 0x001D528B
	// (set) Token: 0x06008DB6 RID: 36278 RVA: 0x001D7093 File Offset: 0x001D5293
	public float ImpactsCount { get; set; }

	// Token: 0x06008DB7 RID: 36279 RVA: 0x001D709C File Offset: 0x001D529C
	public GClass2200(GClass2217 descriptor) : this(descriptor.Type, descriptor.Amount, descriptor.OverDamageFrom, descriptor.Blunt, descriptor.SourceId)
	{
		this.ImpactsCount = descriptor.ImpactsCount;
	}

	// Token: 0x06008DB8 RID: 36280 RVA: 0x001D70CE File Offset: 0x001D52CE
	public GClass2200(EDamageType type, float amount, EBodyPart? overDamageFrom, bool blunt = false, string sourceId = null)
	{
		this.Type = type;
		this.Amount = amount;
		this.OverDamageFrom = overDamageFrom;
		this.Blunt = blunt;
		this.SourceId = sourceId;
		this.ImpactsCount = 1f;
	}

	// Token: 0x06008DB9 RID: 36281 RVA: 0x004A3058 File Offset: 0x004A1258
	public bool IsEqual(GClass2200 damageStats, bool compareShots = false)
	{
		if (!compareShots && !string.IsNullOrEmpty(this.SourceId))
		{
			return false;
		}
		if (this.SourceId == damageStats.SourceId && this.Type == damageStats.Type)
		{
			EBodyPart? overDamageFrom = this.OverDamageFrom;
			EBodyPart? overDamageFrom2 = damageStats.OverDamageFrom;
			return overDamageFrom.GetValueOrDefault() == overDamageFrom2.GetValueOrDefault() & overDamageFrom != null == (overDamageFrom2 != null);
		}
		return false;
	}

	// Token: 0x06008DBA RID: 36282 RVA: 0x001D7106 File Offset: 0x001D5306
	public void Add(GClass2200 damage)
	{
		this.Amount += damage.Amount;
		this.ImpactsCount += damage.ImpactsCount;
	}

	// Token: 0x06008DBB RID: 36283 RVA: 0x001D712E File Offset: 0x001D532E
	public void Remove(float amount)
	{
		this.Amount -= amount;
	}

	// Token: 0x06008DBC RID: 36284 RVA: 0x004A30CC File Offset: 0x004A12CC
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder((string.IsNullOrEmpty(this.SourceId) ? ("DamageType_" + this.Type.ToStringNoBox<EDamageType>()) : (this.SourceId + " Name")).Localized(null));
		if (!string.IsNullOrEmpty(this.SourceId) && this.ImpactsCount > 1f)
		{
			stringBuilder.AppendFormat(" ({0})", this.ImpactsCount);
		}
		if (this.Blunt)
		{
			stringBuilder.AppendFormat(" <b>({0})</b>", "UI/DamageProperty_Blunt".Localized(null));
		}
		if (this.OverDamageFrom != null)
		{
			stringBuilder.AppendFormat(" <b>({0} {1})</b>", "UI/DamageProperty_Collateral".Localized(null), this.OverDamageFrom.ToString().Localized(null));
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06008DBD RID: 36285 RVA: 0x001D713E File Offset: 0x001D533E
	public GClass2200 Clone()
	{
		return new GClass2200(new GClass2217(this));
	}

	// Token: 0x04007566 RID: 30054
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x04007567 RID: 30055
	public readonly EDamageType Type;

	// Token: 0x04007568 RID: 30056
	public readonly string SourceId;

	// Token: 0x04007569 RID: 30057
	public readonly EBodyPart? OverDamageFrom;

	// Token: 0x0400756A RID: 30058
	public readonly bool Blunt;

	// Token: 0x0400756B RID: 30059
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x02002A33 RID: 10803
	public enum EDamageResult
	{
		// Token: 0x0400EFF3 RID: 61427
		[GAttribute24("None")]
		None,
		// Token: 0x0400EFF4 RID: 61428
		[GAttribute24("Regular")]
		Regular,
		// Token: 0x0400EFF5 RID: 61429
		[GAttribute24("Lethal")]
		Lethal
	}
}
