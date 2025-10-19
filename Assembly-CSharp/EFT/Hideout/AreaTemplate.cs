using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001419 RID: 5145
	[Serializable]
	public class AreaTemplate : SerializedScriptableObject
	{
		// Token: 0x170018AF RID: 6319
		// (get) Token: 0x0600A553 RID: 42323 RVA: 0x001E5C2C File Offset: 0x001E3E2C
		public int MaxLevel
		{
			get
			{
				if (this.Stages.Count <= 0)
				{
					return 0;
				}
				return this.Stages.Count - 1;
			}
		}

		// Token: 0x170018B0 RID: 6320
		// (get) Token: 0x0600A554 RID: 42324 RVA: 0x001E5C4B File Offset: 0x001E3E4B
		public string Name
		{
			get
			{
				return this.Type.LocalizeAreaName();
			}
		}

		// Token: 0x0600A555 RID: 42325 RVA: 0x004F0FB0 File Offset: 0x004EF1B0
		public void Init()
		{
			foreach (KeyValuePair<int, Stage> keyValuePair in this.Stages)
			{
				int num;
				Stage stage;
				keyValuePair.Deconstruct(out num, out stage);
				int level = num;
				Stage stage2 = stage;
				stage2.Sounds.FallbackSounds = this.DefaultSounds;
				stage2.Level = level;
			}
		}

		// Token: 0x0600A556 RID: 42326 RVA: 0x004F1024 File Offset: 0x004EF224
		public void UpdateData(AreaTemplate template)
		{
			this.Id = template.Id;
			this.Type = template.Type;
			this.NeedsFuel = template.NeedsFuel;
			this.Enabled = template.Enabled;
			this.TakeFromSlotLocked = template.TakeFromSlotLocked;
			this.CraftGivesExp = template.CraftGivesExp;
			this.DisplayLevel = template.DisplayLevel;
			this.Requirements = template.Requirements;
			this.ParentAreaId = template.ParentAreaId;
		}

		// Token: 0x040085D1 RID: 34257
		public string Id;

		// Token: 0x040085D2 RID: 34258
		public bool Enabled;

		// Token: 0x040085D3 RID: 34259
		public bool NeedsFuel;

		// Token: 0x040085D4 RID: 34260
		public bool CraftGivesExp;

		// Token: 0x040085D5 RID: 34261
		public bool TakeFromSlotLocked;

		// Token: 0x040085D6 RID: 34262
		public EAreaType Type;

		// Token: 0x040085D7 RID: 34263
		public bool DisplayLevel;

		// Token: 0x040085D8 RID: 34264
		public string ParentAreaId;

		// Token: 0x040085D9 RID: 34265
		public float stashGridStep = 0.25f;

		// Token: 0x040085DA RID: 34266
		[JsonIgnore]
		public GClass2447 AreaBehaviour;

		// Token: 0x040085DB RID: 34267
		[JsonIgnore]
		public Sprite AreaIcon;

		// Token: 0x040085DC RID: 34268
		[JsonIgnore]
		public int CameraTimePosition;

		// Token: 0x040085DD RID: 34269
		[JsonIgnore]
		public bool IsElite;

		// Token: 0x040085DE RID: 34270
		[JsonIgnore]
		public readonly Dictionary<ELightStatus, float> PowerDelays = new Dictionary<ELightStatus, float>();

		// Token: 0x040085DF RID: 34271
		[JsonIgnore]
		public Dictionary<EAreaActivityType, AudioClip> DefaultSounds = new Dictionary<EAreaActivityType, AudioClip>();

		// Token: 0x040085E0 RID: 34272
		[HideInInspector]
		public RelatedRequirements Requirements = new RelatedRequirements();

		// Token: 0x040085E1 RID: 34273
		public Dictionary<int, Stage> Stages = new Dictionary<int, Stage>();
	}
}
