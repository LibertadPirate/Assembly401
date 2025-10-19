using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Communications;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.Chat
{
	// Token: 0x02002054 RID: 8276
	public class ProfileEventsWindow : Window<GClass3837>
	{
		// Token: 0x0601017E RID: 65918 RVA: 0x00613300 File Offset: 0x00611500
		public override void Awake()
		{
			base.Awake();
			this._applyAllButton.OnClick.AddListener(new UnityAction(this.method_3));
			this._cancelButton.OnClick.AddListener(new UnityAction(this.Close));
		}

		// Token: 0x0601017F RID: 65919 RVA: 0x0061334C File Offset: 0x0061154C
		public GClass3837 Show(IEnumerable<ProfileChangeEvent> profileEvents)
		{
			this.ienumerable_0 = profileEvents;
			this._applyAllButton.gameObject.SetActive(this.ienumerable_0.Count<ProfileChangeEvent>() > 1);
			GClass3837 result = base.Show();
			this.UI.AddDisposable<GClass3822<ProfileChangeEvent, ProfileEventView>>(new GClass3822<ProfileChangeEvent, ProfileEventView>(this.ienumerable_0, this._eventViewTemplate, this._eventsList, new Action<ProfileChangeEvent, ProfileEventView>(this.method_4)));
			return result;
		}

		// Token: 0x06010180 RID: 65920 RVA: 0x00226C94 File Offset: 0x00224E94
		public void method_2(IEnumerable<ProfileChangeEvent> events)
		{
			base.WindowContext.AcceptAndClose(events);
		}

		// Token: 0x06010181 RID: 65921 RVA: 0x00226CA2 File Offset: 0x00224EA2
		public void method_3()
		{
			this.method_2(this.ienumerable_0.Where(new Func<ProfileChangeEvent, bool>(ProfileEventsWindow.Class3388.class3388_0.method_0)));
		}

		// Token: 0x06010183 RID: 65923 RVA: 0x00226CDC File Offset: 0x00224EDC
		[CompilerGenerated]
		public void method_4(ProfileChangeEvent item, ProfileEventView view)
		{
			view.Show(item);
			this.UI.SubscribeEvent<ProfileChangeEvent>(view.OnRedeem, new Action<ProfileChangeEvent>(this.method_5));
		}

		// Token: 0x06010184 RID: 65924 RVA: 0x00226D02 File Offset: 0x00224F02
		[CompilerGenerated]
		public void method_5(ProfileChangeEvent profileEvent)
		{
			this.method_2(new ProfileChangeEvent[]
			{
				profileEvent
			});
		}

		// Token: 0x0400C5AC RID: 50604
		[SerializeField]
		private Transform _eventsList;

		// Token: 0x0400C5AD RID: 50605
		[SerializeField]
		private ProfileEventView _eventViewTemplate;

		// Token: 0x0400C5AE RID: 50606
		[SerializeField]
		private DefaultUIButton _applyAllButton;

		// Token: 0x0400C5AF RID: 50607
		[SerializeField]
		private DefaultUIButton _cancelButton;

		// Token: 0x0400C5B0 RID: 50608
		private IEnumerable<ProfileChangeEvent> ienumerable_0;

		// Token: 0x020037A5 RID: 14245
		[CompilerGenerated]
		[Serializable]
		public class Class3388
		{
			// Token: 0x06015581 RID: 87425 RVA: 0x002602D7 File Offset: 0x0025E4D7
			public bool method_0(ProfileChangeEvent profileEvent)
			{
				return !profileEvent.Redeemed;
			}

			// Token: 0x0401214D RID: 74061
			public static readonly ProfileEventsWindow.Class3388 class3388_0 = new ProfileEventsWindow.Class3388();

			// Token: 0x0401214E RID: 74062
			public static Func<ProfileChangeEvent, bool> func_0;
		}
	}
}
