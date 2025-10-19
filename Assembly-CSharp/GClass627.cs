using System;

// Token: 0x020004D2 RID: 1234
public class GClass627
{
	// Token: 0x06002958 RID: 10584 RVA: 0x0031C4C0 File Offset: 0x0031A6C0
	public GClass627(DamageInfoStruct d)
	{
		this.Damage = d.Damage;
		if (d.HitCollider != null)
		{
			this.Bone = d.HitCollider.name;
		}
		if (d.Weapon != null)
		{
			this.Weapon = d.Weapon.TemplateId;
		}
	}

	// Token: 0x040020CB RID: 8395
	public float Damage;

	// Token: 0x040020CC RID: 8396
	public string Bone = "null";

	// Token: 0x040020CD RID: 8397
	public string Weapon = "null";
}
