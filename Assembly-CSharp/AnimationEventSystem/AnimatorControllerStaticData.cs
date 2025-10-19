using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace AnimationEventSystem
{
	// Token: 0x02000D87 RID: 3463
	[CreateAssetMenu]
	public class AnimatorControllerStaticData : ScriptableObject
	{
		// Token: 0x06006A40 RID: 27200 RVA: 0x001BECA2 File Offset: 0x001BCEA2
		[CanBeNull]
		public List<AnimationEvent> GetEventsByIndex(int index)
		{
			if (this.IsValidListIndex(index))
			{
				return this._stateHashToEventsCollection[index].AnimationEvents;
			}
			Debug.LogErrorFormat("Invalid index for {0}", new object[]
			{
				index
			});
			return null;
		}

		// Token: 0x06006A41 RID: 27201 RVA: 0x001BECD9 File Offset: 0x001BCED9
		public LActionSetup GetLActionSetupById(int lActionSetupId)
		{
			return this._stateHashToLActionSetups[lActionSetupId];
		}

		// Token: 0x06006A42 RID: 27202 RVA: 0x001BECE7 File Offset: 0x001BCEE7
		public bool IsValidListIndex(int index)
		{
			return index >= 0 && index < this._stateHashToEventsCollection.Count;
		}

		// Token: 0x04005D71 RID: 23921
		[SerializeField]
		private List<EventsCollection> _stateHashToEventsCollection;

		// Token: 0x04005D72 RID: 23922
		[SerializeField]
		private List<LActionSetup> _stateHashToLActionSetups;
	}
}
