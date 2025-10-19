using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.Communications;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E68 RID: 7784
	public class NotifierView : UIElement, GInterface483
	{
		// Token: 0x0600F003 RID: 61443 RVA: 0x005D1C48 File Offset: 0x005CFE48
		[UsedImplicitly]
		public void Awake()
		{
			for (int i = 0; i < 4; i++)
			{
				BaseNotificationView baseNotificationView = UnityEngine.Object.Instantiate<BaseNotificationView>(this._defaultNotificationTemplate, this._container, false);
				baseNotificationView.gameObject.SetActive(false);
				this.queue_0.Enqueue(baseNotificationView);
			}
		}

		// Token: 0x0600F004 RID: 61444 RVA: 0x00218F2D File Offset: 0x0021712D
		[UsedImplicitly]
		public void OnDisable()
		{
			this.method_7();
		}

		// Token: 0x0600F005 RID: 61445 RVA: 0x00218F35 File Offset: 0x00217135
		public void Update()
		{
			this.method_0();
		}

		// Token: 0x0600F006 RID: 61446 RVA: 0x005D1C8C File Offset: 0x005CFE8C
		public void method_0()
		{
			if (this.bool_0)
			{
				return;
			}
			if (this.queue_1.Count <= 0)
			{
				return;
			}
			NotificationAbstractClass notification = this.queue_1.Dequeue();
			this.bool_0 = true;
			if (!this.method_1(notification))
			{
				this.bool_0 = false;
			}
		}

		// Token: 0x0600F007 RID: 61447 RVA: 0x00218F3D File Offset: 0x0021713D
		public void Init()
		{
			base.ShowGameObject();
			this.method_7();
			this.notificationManagerClass = Singleton<NotificationManagerClass>.Instance;
			this.notificationManagerClass.OnNotificationReceived += this.method_5;
		}

		// Token: 0x0600F008 RID: 61448 RVA: 0x00218F6D File Offset: 0x0021716D
		public void SetProfileChangeHandlerState(NotifierView.GInterface484 profileChangeHandler, bool active)
		{
			if (active)
			{
				this.ginterface484_0 = profileChangeHandler;
				this.method_6();
				return;
			}
			if (this.ginterface484_0 == profileChangeHandler)
			{
				this.ginterface484_0 = null;
			}
		}

		// Token: 0x0600F009 RID: 61449 RVA: 0x005D1CD4 File Offset: 0x005CFED4
		public bool method_1(NotificationAbstractClass notification)
		{
			NotifierView.Class2978 @class = new NotifierView.Class2978();
			@class.notification = notification;
			if (this.list_0.Any(new Func<BaseNotificationView, bool>(@class.method_0)))
			{
				return false;
			}
			@class.notification.CreateView(this).OnHideComplete += this.method_2;
			NotifierView.smethod_0(@class.notification);
			return true;
		}

		// Token: 0x0600F00A RID: 61450 RVA: 0x00218F90 File Offset: 0x00217190
		public void method_2(NotificationAbstractClass notification, BaseNotificationView view)
		{
			view.OnHideComplete -= this.method_2;
			if (!notification.ShowImmediately)
			{
				this.bool_0 = false;
			}
		}

		// Token: 0x0600F00B RID: 61451 RVA: 0x00218FB3 File Offset: 0x002171B3
		public static void smethod_0(NotificationAbstractClass notification)
		{
			if (Singleton<GUISounds>.Instantiated)
			{
				if (notification.SoundType != null)
				{
					Singleton<GUISounds>.Instance.PlayUISound(notification.SoundType.Value);
					return;
				}
				Singleton<GUISounds>.Instance.PlayNotificationSound();
			}
		}

		// Token: 0x0600F00C RID: 61452 RVA: 0x005D1D34 File Offset: 0x005CFF34
		public BaseNotificationView CreateNotificationView<T>(T notification) where T : NotificationAbstractClass
		{
			foreach (BaseNotificationView baseNotificationView in this._notificationTemplates)
			{
				if (baseNotificationView is GInterface482<T>)
				{
					BaseNotificationView baseNotificationView2 = UnityEngine.Object.Instantiate<BaseNotificationView>(baseNotificationView, this._container, false);
					this.method_3(baseNotificationView2);
					((GInterface482<T>)baseNotificationView2).Init(notification);
					return baseNotificationView2;
				}
			}
			throw new Exception(string.Format("There is no custom notification view for type {0}", typeof(T)));
		}

		// Token: 0x0600F00D RID: 61453 RVA: 0x005D1DA0 File Offset: 0x005CFFA0
		public BaseNotificationView CreateDefaultView(NotificationAbstractClass notification)
		{
			BaseNotificationView baseNotificationView = (this.queue_0.Count > 0) ? this.queue_0.Dequeue() : UnityEngine.Object.Instantiate<BaseNotificationView>(this._defaultNotificationTemplate, this._container, false);
			this.method_3(baseNotificationView);
			baseNotificationView.Init(notification);
			return baseNotificationView;
		}

		// Token: 0x0600F00E RID: 61454 RVA: 0x005D1DEC File Offset: 0x005CFFEC
		public void method_3(BaseNotificationView notificationView)
		{
			if (this.list_0.Contains(notificationView))
			{
				Debug.LogError("Notification instance is already visible.");
				return;
			}
			notificationView.gameObject.SetActive(true);
			notificationView.transform.SetAsLastSibling();
			notificationView.OnHideComplete += this.method_4;
			this.list_0.Add(notificationView);
		}

		// Token: 0x0600F00F RID: 61455 RVA: 0x005D1E48 File Offset: 0x005D0048
		public void method_4(NotificationAbstractClass _, BaseNotificationView baseNotificationView)
		{
			if (baseNotificationView == null)
			{
				return;
			}
			baseNotificationView.OnHideComplete -= this.method_4;
			this.list_0.Remove(baseNotificationView);
			if (baseNotificationView.ReturnToPool)
			{
				baseNotificationView.gameObject.SetActive(false);
				this.queue_0.Enqueue(baseNotificationView);
				return;
			}
			UnityEngine.Object.Destroy(baseNotificationView.gameObject);
		}

		// Token: 0x0600F010 RID: 61456 RVA: 0x00218FE9 File Offset: 0x002171E9
		public void method_5(NotificationAbstractClass notification)
		{
			if (notification is GClass2482)
			{
				this.method_6();
			}
			if (notification.ShowNotification)
			{
				if (notification.ShowImmediately)
				{
					this.method_1(notification);
					return;
				}
				this.queue_1.Enqueue(notification);
			}
		}

		// Token: 0x0600F011 RID: 61457 RVA: 0x005D1EAC File Offset: 0x005D00AC
		public void method_6()
		{
			NotifierView.Class2979 @class = new NotifierView.Class2979();
			@class.notifierView_0 = this;
			if (this.ginterface484_0 == null)
			{
				return;
			}
			@class.notifications = this.notificationManagerClass.ProfileChangeNotifications;
			if (!@class.notifications.Any<GClass2482>())
			{
				return;
			}
			IEnumerable<string> values = @class.notifications.Select(new Func<GClass2482, string>(NotifierView.Class2977.class2977_0.method_0));
			@class.requirement = @class.notifications.Max(new Func<GClass2482, ENotificationRequirements>(NotifierView.Class2977.class2977_0.method_1));
			string description = "UI/Messaging/applied_profile_changes".Localized(EStringCase.Upper) + "\n\n" + string.Join("\n", values);
			GClass3834 gclass = this.gclass3834_0;
			if (gclass != null)
			{
				gclass.CloseSilent();
			}
			this.gclass3834_0 = ItemUiContext.Instance.ShowScrolledMessageWindow(description, new Action(@class.method_0), null, null, 0f, false);
		}

		// Token: 0x0600F012 RID: 61458 RVA: 0x0021901E File Offset: 0x0021721E
		public void method_7()
		{
			if (this.notificationManagerClass == null)
			{
				return;
			}
			this.notificationManagerClass.OnNotificationReceived -= this.method_5;
			this.notificationManagerClass = null;
			this.ginterface484_0 = null;
		}

		// Token: 0x0400B6DD RID: 46813
		private const string string_0 = "UI/Messaging/applied_profile_changes";

		// Token: 0x0400B6DE RID: 46814
		[SerializeField]
		private BaseNotificationView _defaultNotificationTemplate;

		// Token: 0x0400B6DF RID: 46815
		[SerializeField]
		private RectTransform _container;

		// Token: 0x0400B6E0 RID: 46816
		[SerializeField]
		private BaseNotificationView[] _notificationTemplates = Array.Empty<BaseNotificationView>();

		// Token: 0x0400B6E1 RID: 46817
		[SerializeField]
		private EAchievementRarity _debugNotificationRarity;

		// Token: 0x0400B6E2 RID: 46818
		private NotificationManagerClass notificationManagerClass;

		// Token: 0x0400B6E3 RID: 46819
		private const int int_0 = 4;

		// Token: 0x0400B6E4 RID: 46820
		private readonly Queue<BaseNotificationView> queue_0 = new Queue<BaseNotificationView>(4);

		// Token: 0x0400B6E5 RID: 46821
		private readonly List<BaseNotificationView> list_0 = new List<BaseNotificationView>(4);

		// Token: 0x0400B6E6 RID: 46822
		private readonly Queue<NotificationAbstractClass> queue_1 = new Queue<NotificationAbstractClass>();

		// Token: 0x0400B6E7 RID: 46823
		private NotifierView.GInterface484 ginterface484_0;

		// Token: 0x0400B6E8 RID: 46824
		private GClass3834 gclass3834_0;

		// Token: 0x0400B6E9 RID: 46825
		private bool bool_0;

		// Token: 0x02003542 RID: 13634
		public interface GInterface484
		{
			// Token: 0x06014E2A RID: 85546
			void OnProfileChangeApplied(ENotificationRequirements requirements);
		}

		// Token: 0x02003543 RID: 13635
		[CompilerGenerated]
		[Serializable]
		public class Class2977
		{
			// Token: 0x06014E2D RID: 85549 RVA: 0x0025ACCB File Offset: 0x00258ECB
			public string method_0(GClass2482 n)
			{
				return n.Description;
			}

			// Token: 0x06014E2E RID: 85550 RVA: 0x0025ACD3 File Offset: 0x00258ED3
			public ENotificationRequirements method_1(GClass2482 n)
			{
				return n.Requirement;
			}

			// Token: 0x04011957 RID: 72023
			public static readonly NotifierView.Class2977 class2977_0 = new NotifierView.Class2977();

			// Token: 0x04011958 RID: 72024
			public static Func<GClass2482, string> func_0;

			// Token: 0x04011959 RID: 72025
			public static Func<GClass2482, ENotificationRequirements> func_1;
		}

		// Token: 0x02003544 RID: 13636
		[CompilerGenerated]
		public class Class2978
		{
			// Token: 0x06014E30 RID: 85552 RVA: 0x0025ACE3 File Offset: 0x00258EE3
			public bool method_0(BaseNotificationView x)
			{
				return !x.IsHiding && x.HasSameNotification(this.notification);
			}

			// Token: 0x0401195A RID: 72026
			public NotificationAbstractClass notification;
		}

		// Token: 0x02003545 RID: 13637
		[CompilerGenerated]
		public class Class2979
		{
			// Token: 0x06014E32 RID: 85554 RVA: 0x0025AD03 File Offset: 0x00258F03
			public void method_0()
			{
				this.notifications.Clear();
				NotifierView.GInterface484 ginterface484_ = this.notifierView_0.ginterface484_0;
				if (ginterface484_ == null)
				{
					return;
				}
				ginterface484_.OnProfileChangeApplied(this.requirement);
			}

			// Token: 0x0401195B RID: 72027
			public List<GClass2482> notifications;

			// Token: 0x0401195C RID: 72028
			public NotifierView notifierView_0;

			// Token: 0x0401195D RID: 72029
			public ENotificationRequirements requirement;
		}
	}
}
