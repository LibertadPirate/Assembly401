using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001F27 RID: 7975
	public class TypeWriterComponent : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x1700293F RID: 10559
		// (get) Token: 0x0600F5B8 RID: 62904 RVA: 0x0021D7E1 File Offset: 0x0021B9E1
		public bool IsTyping
		{
			get
			{
				return this.bool_0;
			}
		}

		// Token: 0x140003FD RID: 1021
		// (add) Token: 0x0600F5B9 RID: 62905 RVA: 0x005E99A4 File Offset: 0x005E7BA4
		// (remove) Token: 0x0600F5BA RID: 62906 RVA: 0x005E99DC File Offset: 0x005E7BDC
		public event Action OnTypeComplete
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600F5BB RID: 62907 RVA: 0x0021D7E9 File Offset: 0x0021B9E9
		public void Awake()
		{
			if (!this._textComponent)
			{
				this._textComponent = base.GetComponent<TMP_Text>();
			}
		}

		// Token: 0x0600F5BC RID: 62908 RVA: 0x0021D804 File Offset: 0x0021BA04
		public void OnEnable()
		{
			if (this.playOnEnable && !string.IsNullOrEmpty(this._textComponent.text))
			{
				this.StartTypingText(this._textComponent.text);
			}
		}

		// Token: 0x0600F5BD RID: 62909 RVA: 0x0021D831 File Offset: 0x0021BA31
		public void OnDisable()
		{
			this.method_0();
		}

		// Token: 0x0600F5BE RID: 62910 RVA: 0x0021D839 File Offset: 0x0021BA39
		public void OnPointerClick(PointerEventData eventData)
		{
			if (this.skipOnClick && this.bool_0 && EFTDateTimeClass.UtcNow >= this.dateTime_0.AddSeconds((double)this.minSkipTime))
			{
				this.CompleteTyping();
			}
		}

		// Token: 0x0600F5BF RID: 62911 RVA: 0x0021D86F File Offset: 0x0021BA6F
		public void StartTypingText(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			this.method_0();
			this.string_0 = text;
			this.coroutine_0 = base.StartCoroutine(this.method_1(text));
		}

		// Token: 0x0600F5C0 RID: 62912 RVA: 0x0021D89A File Offset: 0x0021BA9A
		public void method_0()
		{
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
				this.coroutine_0 = null;
			}
			this.bool_0 = false;
		}

		// Token: 0x0600F5C1 RID: 62913 RVA: 0x005E9A14 File Offset: 0x005E7C14
		public void CompleteTyping()
		{
			if (!this.bool_0)
			{
				return;
			}
			this.method_0();
			this._textComponent.text = this.string_0;
			this._textComponent.maxVisibleCharacters = int.MaxValue;
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600F5C2 RID: 62914 RVA: 0x0021D8BE File Offset: 0x0021BABE
		public IEnumerator method_1(string text)
		{
			TypeWriterComponent.Class3131 @class = new TypeWriterComponent.Class3131(0);
			@class.typeWriterComponent_0 = this;
			@class.text = text;
			return @class;
		}

		// Token: 0x0600F5C3 RID: 62915 RVA: 0x005E9A64 File Offset: 0x005E7C64
		public static List<TypeWriterComponent.Struct1157> smethod_0(string text)
		{
			List<TypeWriterComponent.Struct1157> list = new List<TypeWriterComponent.Struct1157>();
			bool isTag = false;
			foreach (char c in text)
			{
				if (c == '<')
				{
					isTag = true;
				}
				list.Add(new TypeWriterComponent.Struct1157(c, isTag));
				if (c == '>')
				{
					isTag = false;
				}
			}
			return list;
		}

		// Token: 0x0400BCAB RID: 48299
		[SerializeField]
		private TMP_Text _textComponent;

		// Token: 0x0400BCAC RID: 48300
		[Space]
		[SerializeField]
		private float charTypeDelay = 0.02f;

		// Token: 0x0400BCAD RID: 48301
		[SerializeField]
		private float punctuationDelay = 0.05f;

		// Token: 0x0400BCAE RID: 48302
		[SerializeField]
		private bool playOnEnable;

		// Token: 0x0400BCAF RID: 48303
		[SerializeField]
		private bool skipOnClick = true;

		// Token: 0x0400BCB0 RID: 48304
		[SerializeField]
		private float minSkipTime;

		// Token: 0x0400BCB1 RID: 48305
		private string string_0;

		// Token: 0x0400BCB2 RID: 48306
		private Coroutine coroutine_0;

		// Token: 0x0400BCB3 RID: 48307
		private bool bool_0;

		// Token: 0x0400BCB4 RID: 48308
		private DateTime dateTime_0;

		// Token: 0x0400BCB5 RID: 48309
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x0200363D RID: 13885
		public struct Struct1157
		{
			// Token: 0x060150CA RID: 86218 RVA: 0x0025CC68 File Offset: 0x0025AE68
			public Struct1157(char character, bool isTag)
			{
				this.character = character;
				this.isTag = isTag;
			}

			// Token: 0x04011CA8 RID: 72872
			public readonly char character;

			// Token: 0x04011CA9 RID: 72873
			public readonly bool isTag;
		}
	}
}
