using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.InputSystem
{
	// Token: 0x02001385 RID: 4997
	public abstract class InputNodeAbstract : SerializedMonoBehaviour
	{
		// Token: 0x06009FD3 RID: 40915 RVA: 0x004DFC88 File Offset: 0x004DDE88
		public void CheckDuplicateChildren()
		{
			HashSet<InputNode> hashSet = new HashSet<InputNode>();
			for (int i = this._children.Count - 1; i >= 0; i--)
			{
				if (hashSet.Contains(this._children[i]))
				{
					this._children.RemoveAt(i);
				}
				else
				{
					hashSet.Add(this._children[i]);
				}
			}
		}

		// Token: 0x06009FD4 RID: 40916 RVA: 0x004DFCE8 File Offset: 0x004DDEE8
		public virtual void TranslateInput(List<ECommand> commands, ref float[] axes, ref ECursorResult shouldLockCursor)
		{
			using (GClass4062.BeginSampleWithToken("InputNodeAbstract:28.TranslateInput", "TranslateInput"))
			{
				this.list_0.Clear();
				foreach (InputNode item in this._children)
				{
					this.list_0.Insert(0, item);
				}
				foreach (InputNode inputNode in this.list_0)
				{
					if (inputNode != null && inputNode.enabled && inputNode.gameObject.activeSelf && this._children.Contains(inputNode))
					{
						inputNode.TranslateInput(commands, ref axes, ref shouldLockCursor);
					}
				}
			}
		}

		// Token: 0x06009FD5 RID: 40917 RVA: 0x001E24DE File Offset: 0x001E06DE
		public InputNodeAbstract()
		{
		}

		// Token: 0x040082AA RID: 33450
		[SerializeField]
		protected List<InputNode> _children = new List<InputNode>();

		// Token: 0x040082AB RID: 33451
		private readonly List<InputNode> list_0 = new List<InputNode>();
	}
}
