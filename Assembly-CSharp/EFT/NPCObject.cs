using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.AnimationSequencePlayer;
using UnityEngine;
using UnityEngine.Events;

namespace EFT
{
	// Token: 0x020012A4 RID: 4772
	public class NPCObject : MonoBehaviour
	{
		// Token: 0x0600989F RID: 39071 RVA: 0x004C5710 File Offset: 0x004C3910
		public static NPCObject Get(Profile.ETraderType source)
		{
			NPCObject result;
			if (!NPCObject.dictionary_0.TryGetValue(source, out result))
			{
				throw new NullReferenceException(string.Format("NPC {0} not loaded", source));
			}
			return result;
		}

		// Token: 0x060098A0 RID: 39072 RVA: 0x004C5744 File Offset: 0x004C3944
		public Task PlayAction(GClass4067 animationData)
		{
			NPCObject.Struct554 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.npcobject_0 = this;
			@struct.animationData = animationData;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<NPCObject.Struct554>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060098A1 RID: 39073 RVA: 0x001DD510 File Offset: 0x001DB710
		public void GoIn(EftGamePlayerOwner playerOwner, Transform cameraTransform)
		{
			UnityEvent<EftGamePlayerOwner, Transform> onEnter = this._onEnter;
			if (onEnter == null)
			{
				return;
			}
			onEnter.Invoke(playerOwner, cameraTransform);
		}

		// Token: 0x060098A2 RID: 39074 RVA: 0x001DD524 File Offset: 0x001DB724
		public void GoOut()
		{
			UnityEvent onExit = this._onExit;
			if (onExit == null)
			{
				return;
			}
			onExit.Invoke();
		}

		// Token: 0x060098A3 RID: 39075 RVA: 0x001DD536 File Offset: 0x001DB736
		public void Awake()
		{
			this.sequenceReader_0 = base.GetComponent<SequenceReader>();
			GClass4066.Component<SequenceReader>(this.sequenceReader_0);
			NPCObject.dictionary_0.TryAdd(this._npc, this);
		}

		// Token: 0x060098A4 RID: 39076 RVA: 0x001DD562 File Offset: 0x001DB762
		public void OnDestroy()
		{
			NPCObject.dictionary_0.Remove(this._npc);
		}

		// Token: 0x04007D06 RID: 32006
		private static readonly Dictionary<Profile.ETraderType, NPCObject> dictionary_0 = new Dictionary<Profile.ETraderType, NPCObject>();

		// Token: 0x04007D07 RID: 32007
		[SerializeField]
		private Profile.ETraderType _npc;

		// Token: 0x04007D08 RID: 32008
		private SequenceReader sequenceReader_0;

		// Token: 0x04007D09 RID: 32009
		[SerializeField]
		private UnityEvent<EftGamePlayerOwner, Transform> _onEnter;

		// Token: 0x04007D0A RID: 32010
		[SerializeField]
		private UnityEvent _onExit;
	}
}
