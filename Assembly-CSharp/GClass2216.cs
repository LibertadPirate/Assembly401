using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Newtonsoft.Json;

// Token: 0x0200119F RID: 4511
[GAttribute29]
public class GClass2216
{
	// Token: 0x06008E22 RID: 36386 RVA: 0x001D75B2 File Offset: 0x001D57B2
	public GClass2216()
	{
	}

	// Token: 0x06008E23 RID: 36387 RVA: 0x004A3F2C File Offset: 0x004A212C
	public GClass2216(GClass2198 damageHistory)
	{
		this.LethalDamagePart = damageHistory.LethalDamagePart;
		if (damageHistory.LethalDamage != null)
		{
			this.LethalDamage = new GClass2217(damageHistory.LethalDamage);
		}
		foreach (KeyValuePair<EBodyPart, List<GClass2200>> keyValuePair in damageHistory.BodyParts)
		{
			EBodyPart ebodyPart;
			List<GClass2200> list;
			keyValuePair.Deconstruct(out ebodyPart, out list);
			EBodyPart key = ebodyPart;
			List<GClass2200> bodyPartDamage = list;
			this.BodyParts.Add(key, new GClass2215(bodyPartDamage));
		}
	}

	// Token: 0x06008E24 RID: 36388 RVA: 0x004A3FE0 File Offset: 0x004A21E0
	[OnSerializing]
	public void method_0(StreamingContext context)
	{
		this.Dictionary_0 = this.BodyParts.ToDictionary(new Func<KeyValuePair<EBodyPart, GClass2215>, EBodyPart>(GClass2216.Class1417.class1417_0.method_0), new Func<KeyValuePair<EBodyPart, GClass2215>, List<GClass2217>>(GClass2216.Class1417.class1417_0.method_1));
	}

	// Token: 0x06008E25 RID: 36389 RVA: 0x004A403C File Offset: 0x004A223C
	[OnDeserialized]
	public void method_1(StreamingContext context)
	{
		this.BodyParts = this.Dictionary_0.ToDictionary(new Func<KeyValuePair<EBodyPart, List<GClass2217>>, EBodyPart>(GClass2216.Class1417.class1417_0.method_2), new Func<KeyValuePair<EBodyPart, List<GClass2217>>, GClass2215>(GClass2216.Class1417.class1417_0.method_3));
	}

	// Token: 0x040075D4 RID: 30164
	[JsonProperty("LethalDamagePart")]
	public EBodyPart LethalDamagePart;

	// Token: 0x040075D5 RID: 30165
	[JsonProperty("LethalDamage")]
	[GAttribute30]
	public GClass2217 LethalDamage;

	// Token: 0x040075D6 RID: 30166
	[JsonIgnore]
	public Dictionary<EBodyPart, GClass2215> BodyParts = new Dictionary<EBodyPart, GClass2215>();

	// Token: 0x040075D7 RID: 30167
	[JsonProperty("BodyParts")]
	[GAttribute31]
	public Dictionary<EBodyPart, List<GClass2217>> Dictionary_0 = new Dictionary<EBodyPart, List<GClass2217>>();

	// Token: 0x02002A40 RID: 10816
	[CompilerGenerated]
	[Serializable]
	public class Class1417
	{
		// Token: 0x06012959 RID: 76121 RVA: 0x0024236A File Offset: 0x0024056A
		public EBodyPart method_0(KeyValuePair<EBodyPart, GClass2215> pair)
		{
			return pair.Key;
		}

		// Token: 0x0601295A RID: 76122 RVA: 0x00242373 File Offset: 0x00240573
		public List<GClass2217> method_1(KeyValuePair<EBodyPart, GClass2215> pair)
		{
			return pair.Value.DamageList;
		}

		// Token: 0x0601295B RID: 76123 RVA: 0x00242381 File Offset: 0x00240581
		public EBodyPart method_2(KeyValuePair<EBodyPart, List<GClass2217>> pair)
		{
			return pair.Key;
		}

		// Token: 0x0601295C RID: 76124 RVA: 0x0024238A File Offset: 0x0024058A
		public GClass2215 method_3(KeyValuePair<EBodyPart, List<GClass2217>> pair)
		{
			return new GClass2215(pair.Value);
		}

		// Token: 0x0400F050 RID: 61520
		public static readonly GClass2216.Class1417 class1417_0 = new GClass2216.Class1417();

		// Token: 0x0400F051 RID: 61521
		public static Func<KeyValuePair<EBodyPart, GClass2215>, EBodyPart> func_0;

		// Token: 0x0400F052 RID: 61522
		public static Func<KeyValuePair<EBodyPart, GClass2215>, List<GClass2217>> func_1;

		// Token: 0x0400F053 RID: 61523
		public static Func<KeyValuePair<EBodyPart, List<GClass2217>>, EBodyPart> func_2;

		// Token: 0x0400F054 RID: 61524
		public static Func<KeyValuePair<EBodyPart, List<GClass2217>>, GClass2215> func_3;
	}
}
