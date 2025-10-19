using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Newtonsoft.Json;
using uLipSync;
using UnityEngine;

namespace EFT.AnimationSequencePlayer
{
	// Token: 0x020021B3 RID: 8627
	public class SequenceReader : MonoBehaviour
	{
		// Token: 0x06010BF2 RID: 68594 RVA: 0x0063AE38 File Offset: 0x00639038
		public void Awake()
		{
			this.animator_0 = base.GetComponent<Animator>();
			GClass4066.Component<Animator>(this.animator_0);
			this.uLipSyncBakedDataPlayer_0 = base.GetComponent<uLipSyncBakedDataPlayer>();
			GClass4066.Component<uLipSyncBakedDataPlayer>(this.uLipSyncBakedDataPlayer_0);
			this.animationDictionary_0 = base.GetComponent<AnimationDictionary>();
			GClass4066.Component<AnimationDictionary>(this.animationDictionary_0);
			this.secondaryAnimationDictionary_0 = base.GetComponent<SecondaryAnimationDictionary>();
			GClass4066.Component<SecondaryAnimationDictionary>(this.secondaryAnimationDictionary_0);
			this.lipSyncDictionary_0 = base.GetComponent<LipSyncDictionary>();
			GClass4066.Component<LipSyncDictionary>(this.lipSyncDictionary_0);
		}

		// Token: 0x06010BF3 RID: 68595 RVA: 0x0022E16D File Offset: 0x0022C36D
		public bool method_0(out GClass4067 animationData)
		{
			animationData = new GClass4067(null, null, null, null, null);
			if (string.IsNullOrEmpty(this.json))
			{
				return false;
			}
			animationData = JsonConvert.DeserializeObject<GClass4067>(this.json);
			return true;
		}

		// Token: 0x06010BF4 RID: 68596 RVA: 0x0063AEC0 File Offset: 0x006390C0
		[ContextMenu("Play")]
		public void Play()
		{
			try
			{
				GClass4067 gclass;
				if (!this.method_0(out gclass))
				{
					throw new JsonException("[AnimSeqReader] Parse json failed!");
				}
				GClass4065.RunCombinedSequence(this.animator_0, this.animationDictionary_0, gclass.animKeysWithParams, this.secondaryAnimationDictionary_0, gclass.secondaryAnimKeysWithParams, this.uLipSyncBakedDataPlayer_0, this.lipSyncDictionary_0, gclass.lipSyncKeysWithParams, gclass.subtitleKeysWithParams).HandleExceptions();
			}
			catch (Exception ex)
			{
				Debug.LogError("[AnimSeqReader] Error running sequence: " + ex.Message);
			}
		}

		// Token: 0x06010BF5 RID: 68597 RVA: 0x0063AF4C File Offset: 0x0063914C
		public Task Play(GClass4067 animationData)
		{
			SequenceReader.Struct1312 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.sequenceReader_0 = this;
			@struct.animationData = animationData;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SequenceReader.Struct1312>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0400CD59 RID: 52569
		[TextArea(4, 32)]
		public string json;

		// Token: 0x0400CD5A RID: 52570
		private Animator animator_0;

		// Token: 0x0400CD5B RID: 52571
		private uLipSyncBakedDataPlayer uLipSyncBakedDataPlayer_0;

		// Token: 0x0400CD5C RID: 52572
		private AnimationDictionary animationDictionary_0;

		// Token: 0x0400CD5D RID: 52573
		private SecondaryAnimationDictionary secondaryAnimationDictionary_0;

		// Token: 0x0400CD5E RID: 52574
		private LipSyncDictionary lipSyncDictionary_0;
	}
}
