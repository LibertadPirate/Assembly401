using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.InputSystem
{
	// Token: 0x02001388 RID: 5000
	[RequireComponent(typeof(InputManager))]
	public class InputTree : InputNodeAbstract, IInputTree
	{
		// Token: 0x1700178A RID: 6026
		// (get) Token: 0x06009FE5 RID: 40933 RVA: 0x001E2546 File Offset: 0x001E0746
		// (set) Token: 0x06009FE6 RID: 40934 RVA: 0x001E254E File Offset: 0x001E074E
		public InputManager InputManager_0 { get; set; }

		// Token: 0x06009FE7 RID: 40935 RVA: 0x001E2557 File Offset: 0x001E0757
		public void Awake()
		{
			this.InputManager_0 = base.gameObject.GetComponent<InputManager>();
			this.InputManager_0.TranslateDelegate = new GDelegate77(this.TranslateInput);
		}

		// Token: 0x06009FE8 RID: 40936 RVA: 0x001E2582 File Offset: 0x001E0782
		public void AddWithLowPriority(InputNode node)
		{
			this._children.Insert(0, node);
		}

		// Token: 0x06009FE9 RID: 40937 RVA: 0x001E2591 File Offset: 0x001E0791
		public void Add(InputNode node)
		{
			this._children.Add(node);
		}

		// Token: 0x06009FEA RID: 40938 RVA: 0x001E259F File Offset: 0x001E079F
		public void Remove(InputNode node)
		{
			this._children.Remove(node);
		}

		// Token: 0x06009FEB RID: 40939 RVA: 0x001E25AE File Offset: 0x001E07AE
		public bool Contains(InputNode node)
		{
			return this._children.Contains(node);
		}

		// Token: 0x040082BC RID: 33468
		[CompilerGenerated]
		private InputManager inputManager_0;
	}
}
