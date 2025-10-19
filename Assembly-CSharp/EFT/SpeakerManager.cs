using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001209 RID: 4617
	public class SpeakerManager : MonoBehaviour
	{
		// Token: 0x17001605 RID: 5637
		// (get) Token: 0x060090E5 RID: 37093 RVA: 0x001D8FF1 File Offset: 0x001D71F1
		// (set) Token: 0x060090E6 RID: 37094 RVA: 0x001D8FF9 File Offset: 0x001D71F9
		public List<PhraseSpeakerClass> Speakers { get; set; }

		// Token: 0x060090E7 RID: 37095 RVA: 0x001D9002 File Offset: 0x001D7202
		public SpeakerManager()
		{
			this.Speakers = new List<PhraseSpeakerClass>();
		}

		// Token: 0x060090E8 RID: 37096 RVA: 0x001D902B File Offset: 0x001D722B
		public void AddSpeaker(PhraseSpeakerClass speaker)
		{
			this.Speakers.Add(speaker);
		}

		// Token: 0x060090E9 RID: 37097 RVA: 0x001D9039 File Offset: 0x001D7239
		public void RemoveSpeaker(PhraseSpeakerClass speaker)
		{
			if (!this.Speakers.Contains(speaker))
			{
				return;
			}
			this.Speakers.Remove(speaker);
		}

		// Token: 0x060090EA RID: 37098 RVA: 0x004AFEE4 File Offset: 0x004AE0E4
		public void ManualUpdate(float dt)
		{
			for (int i = 0; i < this.Speakers.Count; i++)
			{
				this.Speakers[i].ManualUpdate(dt);
			}
		}

		// Token: 0x060090EB RID: 37099 RVA: 0x004AFF1C File Offset: 0x004AE11C
		public PhraseSpeakerClass GetSpeaker(int id)
		{
			SpeakerManager.Class1462 @class = new SpeakerManager.Class1462();
			@class.id = id;
			return this.Speakers.FirstOrDefault(new Func<PhraseSpeakerClass, bool>(@class.method_0));
		}

		// Token: 0x060090EC RID: 37100 RVA: 0x004AFF50 File Offset: 0x004AE150
		public ETagStatus GetGroupStatus(PhraseSpeakerClass speaker)
		{
			GClass2291 gclass;
			if (!this.dictionary_0.TryGetValue(speaker.Id, out gclass))
			{
				return ETagStatus.Solo;
			}
			return gclass.GetGroupStatus(speaker);
		}

		// Token: 0x060090ED RID: 37101 RVA: 0x004AFF7C File Offset: 0x004AE17C
		public bool FreeToSpeak(EPhraseTrigger trigger, int id)
		{
			GClass2291 gclass;
			if (!this.dictionary_0.TryGetValue(id, out gclass))
			{
				return true;
			}
			for (int i = gclass.Blockers.Count - 1; i > -1; i--)
			{
				if (gclass.Blockers[i].Time < Time.time)
				{
					gclass.Blockers.RemoveAt(i);
				}
				else if (gclass.Blockers[i].Event == trigger)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060090EE RID: 37102 RVA: 0x004AFFF4 File Offset: 0x004AE1F4
		public void RemoveFromGroup(Player player)
		{
			SpeakerManager.Class1463 @class = new SpeakerManager.Class1463();
			@class.player = player;
			GClass2291 gclass = this.list_0.FirstOrDefault(new Func<GClass2291, bool>(@class.method_0));
			if (gclass != null)
			{
				@class.player.Speaker.OnPhraseTold -= this.method_0;
				gclass.Members.Remove(@class.player);
				if (this.dictionary_0.ContainsKey(@class.player.PlayerId))
				{
					this.dictionary_0.Remove(@class.player.PlayerId);
				}
				if (gclass.Members.Count == 0)
				{
					this.list_0.Remove(gclass);
				}
			}
		}

		// Token: 0x060090EF RID: 37103 RVA: 0x004B00A0 File Offset: 0x004AE2A0
		public GClass2291 AddNewGroup(string groupId)
		{
			if (this.list_0 == null)
			{
				this.list_0 = new List<GClass2291>();
			}
			GClass2291 gclass = new GClass2291
			{
				GroupId = groupId
			};
			this.list_0.Add(gclass);
			return gclass;
		}

		// Token: 0x060090F0 RID: 37104 RVA: 0x004B00DC File Offset: 0x004AE2DC
		public void AssignToGroup(EPlayerSide side, Player player)
		{
			SpeakerManager.Class1464 @class = new SpeakerManager.Class1464();
			@class.groupId = ((side == EPlayerSide.Savage) ? "Scav" : player.Profile.Info.GroupId);
			GClass2291 gclass = this.list_0.FirstOrDefault(new Func<GClass2291, bool>(@class.method_0)) ?? this.AddNewGroup(@class.groupId);
			player.Speaker.OnPhraseTold += this.method_0;
			gclass.Members.Add(player);
			if (string.IsNullOrEmpty(@class.groupId))
			{
				return;
			}
			if (this.dictionary_0.ContainsKey(player.PlayerId))
			{
				Debug.LogErrorFormat("GroupBySpeaker already contains player.PlayerId:{0}", new object[]
				{
					player.PlayerId
				});
			}
			this.dictionary_0[player.PlayerId] = gclass;
		}

		// Token: 0x060090F1 RID: 37105 RVA: 0x001D9057 File Offset: 0x001D7257
		public void method_0(EPhraseTrigger trigger, TaggedClip clip, TagBank bank, PhraseSpeakerClass speaker)
		{
		}

		// Token: 0x060090F2 RID: 37106 RVA: 0x001D9059 File Offset: 0x001D7259
		public bool method_1(int id1, int id2)
		{
			return this.dictionary_0.ContainsKey(id1) && this.dictionary_0.ContainsKey(id2) && this.dictionary_0[id1] == this.dictionary_0[id2];
		}

		// Token: 0x060090F3 RID: 37107 RVA: 0x001D9093 File Offset: 0x001D7293
		public void GroupEvent(int speakerId, EPhraseTrigger @event, Vector3 position, ETagStatus tags, int probability = 50)
		{
		}

		// Token: 0x04007968 RID: 31080
		private List<GClass2291> list_0 = new List<GClass2291>();

		// Token: 0x04007969 RID: 31081
		[CompilerGenerated]
		private List<PhraseSpeakerClass> list_1;

		// Token: 0x0400796A RID: 31082
		private Dictionary<int, GClass2291> dictionary_0 = new Dictionary<int, GClass2291>();

		// Token: 0x0400796B RID: 31083
		public PhraseSpeakerClass ClientSpeaker;

		// Token: 0x02002A8F RID: 10895
		[CompilerGenerated]
		public class Class1462
		{
			// Token: 0x06012A60 RID: 76384 RVA: 0x00242EF8 File Offset: 0x002410F8
			public bool method_0(PhraseSpeakerClass s)
			{
				return s.Id == this.id;
			}

			// Token: 0x0400F1B9 RID: 61881
			public int id;
		}

		// Token: 0x02002A90 RID: 10896
		[CompilerGenerated]
		public class Class1463
		{
			// Token: 0x06012A62 RID: 76386 RVA: 0x00242F10 File Offset: 0x00241110
			public bool method_0(GClass2291 g)
			{
				return g.Members.Contains(this.player);
			}

			// Token: 0x0400F1BA RID: 61882
			public Player player;
		}

		// Token: 0x02002A91 RID: 10897
		[CompilerGenerated]
		public class Class1464
		{
			// Token: 0x06012A64 RID: 76388 RVA: 0x00242F2B File Offset: 0x0024112B
			public bool method_0(GClass2291 x)
			{
				return x.GroupId == this.groupId;
			}

			// Token: 0x0400F1BB RID: 61883
			public string groupId;
		}
	}
}
