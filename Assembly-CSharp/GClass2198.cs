using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;

// Token: 0x0200118F RID: 4495
public class GClass2198
{
	// Token: 0x06008DB0 RID: 36272 RVA: 0x004A2F88 File Offset: 0x004A1188
	public GClass2198(GClass2216 descriptor)
	{
		this.LethalDamagePart = descriptor.LethalDamagePart;
		if (descriptor.LethalDamage != null)
		{
			this.LethalDamage = new GClass2200(descriptor.LethalDamage);
		}
		foreach (KeyValuePair<EBodyPart, GClass2215> keyValuePair in descriptor.BodyParts)
		{
			EBodyPart ebodyPart;
			GClass2215 gclass;
			keyValuePair.Deconstruct(out ebodyPart, out gclass);
			EBodyPart key = ebodyPart;
			GClass2215 gclass2 = gclass;
			this.BodyParts.Add(key, gclass2.DamageList.Select(new Func<GClass2217, GClass2200>(GClass2198.Class1410.class1410_0.method_0)).ToList<GClass2200>());
		}
	}

	// Token: 0x06008DB1 RID: 36273 RVA: 0x001D7057 File Offset: 0x001D5257
	public void Clear()
	{
		this.BodyParts.Clear();
		this.LethalDamage = null;
		this.LethalDamagePart = EBodyPart.Common;
	}

	// Token: 0x0400755F RID: 30047
	public EBodyPart LethalDamagePart;

	// Token: 0x04007560 RID: 30048
	[CanBeNull]
	public GClass2200 LethalDamage;

	// Token: 0x04007561 RID: 30049
	public readonly Dictionary<EBodyPart, List<GClass2200>> BodyParts = new Dictionary<EBodyPart, List<GClass2200>>();

	// Token: 0x02002A32 RID: 10802
	[CompilerGenerated]
	[Serializable]
	public class Class1410
	{
		// Token: 0x060128F2 RID: 76018 RVA: 0x00241E58 File Offset: 0x00240058
		public GClass2200 method_0(GClass2217 damage)
		{
			return new GClass2200(damage);
		}

		// Token: 0x0400EFF0 RID: 61424
		public static readonly GClass2198.Class1410 class1410_0 = new GClass2198.Class1410();

		// Token: 0x0400EFF1 RID: 61425
		public static Func<GClass2217, GClass2200> func_0;
	}
}
