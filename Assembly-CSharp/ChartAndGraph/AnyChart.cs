using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using ChartAndGraph.Axis;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph
{
	// Token: 0x02000ECB RID: 3787
	[Serializable]
	public abstract class AnyChart : MonoBehaviour, IInternalUse
	{
		// Token: 0x17001050 RID: 4176
		// (get) Token: 0x0600749B RID: 29851 RVA: 0x001C6289 File Offset: 0x001C4489
		public Dictionary<int, string> VerticalValueToStringMap
		{
			get
			{
				return this.mVerticalValueToStringMap;
			}
		}

		// Token: 0x17001051 RID: 4177
		// (get) Token: 0x0600749C RID: 29852 RVA: 0x001C6291 File Offset: 0x001C4491
		public Dictionary<int, string> HorizontalValueToStringMap
		{
			get
			{
				return this.mHorizontalValueToStringMap;
			}
		}

		// Token: 0x17001052 RID: 4178
		// (get) Token: 0x0600749D RID: 29853 RVA: 0x001C6299 File Offset: 0x001C4499
		public virtual Camera TextCameraLink
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001053 RID: 4179
		// (get) Token: 0x0600749E RID: 29854 RVA: 0x001C629C File Offset: 0x001C449C
		public virtual float TextIdleDistanceLink
		{
			get
			{
				return 20f;
			}
		}

		// Token: 0x17001054 RID: 4180
		// (get) Token: 0x0600749F RID: 29855 RVA: 0x001C62A3 File Offset: 0x001C44A3
		// (set) Token: 0x060074A0 RID: 29856 RVA: 0x001C62AB File Offset: 0x001C44AB
		public bool KeepOrthoSize
		{
			get
			{
				return this.keepOrthoSize;
			}
			set
			{
				this.keepOrthoSize = value;
				this.GenerateChart();
			}
		}

		// Token: 0x17001055 RID: 4181
		// (get) Token: 0x060074A1 RID: 29857 RVA: 0x001C62BA File Offset: 0x001C44BA
		// (set) Token: 0x060074A2 RID: 29858 RVA: 0x001C62C2 File Offset: 0x001C44C2
		public bool VRSpaceText
		{
			get
			{
				return this.vRSpaceText;
			}
			set
			{
				this.vRSpaceText = value;
				this.GenerateChart();
			}
		}

		// Token: 0x17001056 RID: 4182
		// (get) Token: 0x060074A3 RID: 29859 RVA: 0x001C62D1 File Offset: 0x001C44D1
		// (set) Token: 0x060074A4 RID: 29860 RVA: 0x001C62D9 File Offset: 0x001C44D9
		public float VRSpaceScale
		{
			get
			{
				return this.vRSpaceScale;
			}
			set
			{
				this.vRSpaceScale = value;
				this.GenerateChart();
			}
		}

		// Token: 0x17001057 RID: 4183
		// (get) Token: 0x060074A5 RID: 29861 RVA: 0x001C62E8 File Offset: 0x001C44E8
		// (set) Token: 0x060074A6 RID: 29862 RVA: 0x001C62F0 File Offset: 0x001C44F0
		public bool IsUnderCanvas { get; set; }

		// Token: 0x17001058 RID: 4184
		// (get) Token: 0x060074A7 RID: 29863 RVA: 0x001C62F9 File Offset: 0x001C44F9
		// (set) Token: 0x060074A8 RID: 29864 RVA: 0x001C6301 File Offset: 0x001C4501
		public bool CanvasChanged { get; set; }

		// Token: 0x060074A9 RID: 29865 RVA: 0x001C630A File Offset: 0x001C450A
		public void mHorizontalAxis_InternalOnDataUpdate(object sender, EventArgs e)
		{
			this.GenerateChart();
		}

		// Token: 0x060074AA RID: 29866 RVA: 0x001C6312 File Offset: 0x001C4512
		public virtual void OnPropertyUpdated()
		{
			this.ValidateProperties();
		}

		// Token: 0x060074AB RID: 29867 RVA: 0x001C631A File Offset: 0x001C451A
		public void mGroupLabels_InternalOnDataChanged(object sender, EventArgs e)
		{
			this.OnLabelSettingsSet();
		}

		// Token: 0x060074AC RID: 29868 RVA: 0x001C6322 File Offset: 0x001C4522
		public void mGroupLabels_InternalOnDataUpdate(object sender, EventArgs e)
		{
			this.OnLabelSettingChanged();
		}

		// Token: 0x060074AD RID: 29869 RVA: 0x001C632A File Offset: 0x001C452A
		public virtual void OnLabelSettingChanged()
		{
		}

		// Token: 0x17001059 RID: 4185
		// (get) Token: 0x060074AE RID: 29870
		public abstract float TotalDepthLink { get; }

		// Token: 0x1700105A RID: 4186
		// (get) Token: 0x060074AF RID: 29871
		public abstract float TotalHeightLink { get; }

		// Token: 0x1700105B RID: 4187
		// (get) Token: 0x060074B0 RID: 29872
		public abstract float TotalWidthLink { get; }

		// Token: 0x060074B1 RID: 29873 RVA: 0x001C632C File Offset: 0x001C452C
		public virtual double GetScrollOffset(int axis)
		{
			return 0.0;
		}

		// Token: 0x1700105C RID: 4188
		// (get) Token: 0x060074B2 RID: 29874 RVA: 0x001C6337 File Offset: 0x001C4537
		public bool HideHierarchy
		{
			get
			{
				return this.hideHierarchy;
			}
		}

		// Token: 0x060074B3 RID: 29875 RVA: 0x001C633F File Offset: 0x001C453F
		public virtual void OnAxisValuesChanged()
		{
		}

		// Token: 0x060074B4 RID: 29876 RVA: 0x001C6341 File Offset: 0x001C4541
		public virtual void OnLabelSettingsSet()
		{
		}

		// Token: 0x060074B5 RID: 29877 RVA: 0x001C6343 File Offset: 0x001C4543
		public virtual void Start()
		{
			if (!base.gameObject.activeInHierarchy)
			{
				return;
			}
			this.method_0(true);
			this.method_2();
		}

		// Token: 0x060074B6 RID: 29878 RVA: 0x0045429C File Offset: 0x0045249C
		public void method_0(bool start)
		{
			Canvas componentInParent = base.GetComponentInParent<Canvas>();
			bool isUnderCanvas = this.IsUnderCanvas;
			this.IsUnderCanvas = (componentInParent != null);
			if (!this.IsUnderCanvas)
			{
				return;
			}
			if (!start)
			{
				if (this.IsUnderCanvas != isUnderCanvas)
				{
					this.CanvasChanged = true;
					this.GenerateChart();
					this.CanvasChanged = false;
				}
				return;
			}
		}

		// Token: 0x060074B7 RID: 29879 RVA: 0x004542F0 File Offset: 0x004524F0
		public void method_1()
		{
			GameObject gameObject = new GameObject("textController", new Type[]
			{
				typeof(RectTransform)
			});
			GClass1664.smethod_3(gameObject, this.hideHierarchy);
			gameObject.transform.SetParent(base.transform);
			gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localPosition = Vector3.zero;
			this.TextController = gameObject.AddComponent<TextController>();
			this.TextController.AnyChart_0 = this;
		}

		// Token: 0x060074B8 RID: 29880 RVA: 0x001C6360 File Offset: 0x001C4560
		public void method_2()
		{
			if (this.TextController != null)
			{
				return;
			}
			this.method_1();
		}

		// Token: 0x1700105D RID: 4189
		// (get) Token: 0x060074B9 RID: 29881 RVA: 0x001C6377 File Offset: 0x001C4577
		public bool Invalidating
		{
			get
			{
				return this.mGenerateOnNextUpdate;
			}
		}

		// Token: 0x060074BA RID: 29882 RVA: 0x001C637F File Offset: 0x001C457F
		public virtual void Invalidate()
		{
			if (this.mGenerating)
			{
				return;
			}
			this.mGenerateOnNextUpdate = true;
		}

		// Token: 0x060074BB RID: 29883 RVA: 0x001C6391 File Offset: 0x001C4591
		public virtual void Update()
		{
			if (!base.gameObject.activeInHierarchy)
			{
				return;
			}
			this.method_0(false);
			if (this.mGenerateOnNextUpdate)
			{
				this.mGenerateOnNextUpdate = false;
				this.GenerateChart();
			}
		}

		// Token: 0x060074BC RID: 29884 RVA: 0x001C63BD File Offset: 0x001C45BD
		public virtual void LateUpdate()
		{
		}

		// Token: 0x060074BD RID: 29885 RVA: 0x001C63BF File Offset: 0x001C45BF
		public virtual void OnValidate()
		{
			if (!base.gameObject.activeInHierarchy)
			{
				return;
			}
			this.ValidateProperties();
			this.method_0(true);
			this.method_2();
		}

		// Token: 0x1700105E RID: 4190
		// (get) Token: 0x060074BE RID: 29886 RVA: 0x001C63E2 File Offset: 0x001C45E2
		// (set) Token: 0x060074BF RID: 29887 RVA: 0x001C63EA File Offset: 0x001C45EA
		public TextController TextController { get; set; }

		// Token: 0x060074C0 RID: 29888
		public abstract bool HasValues(AxisBase axis);

		// Token: 0x060074C1 RID: 29889
		public abstract double MaxValue(AxisBase axis);

		// Token: 0x060074C2 RID: 29890
		public abstract double MinValue(AxisBase axis);

		// Token: 0x060074C3 RID: 29891 RVA: 0x00454390 File Offset: 0x00452590
		public virtual void OnEnable()
		{
			ChartItem[] componentsInChildren = base.GetComponentsInChildren<ChartItem>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i] != null && componentsInChildren[i].gameObject != base.gameObject)
				{
					componentsInChildren[i].gameObject.SetActive(true);
				}
			}
		}

		// Token: 0x060074C4 RID: 29892 RVA: 0x004543E4 File Offset: 0x004525E4
		public virtual void OnDisable()
		{
			ChartItem[] componentsInChildren = base.GetComponentsInChildren<ChartItem>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i] != null && componentsInChildren[i].gameObject != base.gameObject)
				{
					componentsInChildren[i].gameObject.SetActive(false);
				}
			}
		}

		// Token: 0x060074C5 RID: 29893 RVA: 0x00454434 File Offset: 0x00452634
		public void GenerateChart()
		{
			if (this.mGenerating)
			{
				return;
			}
			this.mGenerating = true;
			this.InternalGenerateChart();
			foreach (Transform transform in base.gameObject.GetComponentsInChildren<Transform>())
			{
				if (!(transform == null) && !(transform.gameObject == null))
				{
					transform.gameObject.layer = base.gameObject.layer;
				}
			}
			this.mGenerating = false;
		}

		// Token: 0x060074C6 RID: 29894 RVA: 0x001C63F3 File Offset: 0x001C45F3
		public virtual void InternalGenerateChart()
		{
			if (!base.gameObject.activeInHierarchy)
			{
				return;
			}
			this.mGenerateOnNextUpdate = false;
			if (this.ChartGenerated != null)
			{
				this.ChartGenerated();
			}
		}

		// Token: 0x060074C7 RID: 29895 RVA: 0x004544AC File Offset: 0x004526AC
		public virtual void ClearChart()
		{
			this.mHovered.Clear();
			if (this.TextController != null)
			{
				this.TextController.DestroyAll();
				this.TextController.transform.SetParent(base.transform, false);
			}
			ChartItem[] componentsInChildren = base.GetComponentsInChildren<ChartItem>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i] != null)
				{
					RectMask2D component = componentsInChildren[i].GetComponent<RectMask2D>();
					if (component != null)
					{
						Debug.Log(component.gameObject);
					}
					if ((!(this.TextController != null) || !(componentsInChildren[i].gameObject == this.TextController.gameObject)) && componentsInChildren[i].gameObject != base.gameObject)
					{
						GClass1664.SafeDestroy(componentsInChildren[i].gameObject);
					}
				}
			}
			this.method_2();
			for (int j = 0; j < this.mAxis.Count; j++)
			{
				if (this.mAxis[j] != null && this.mAxis[j].This() != null)
				{
					GClass1664.SafeDestroy(this.mAxis[j].GetGameObject());
				}
			}
			this.mAxis.Clear();
		}

		// Token: 0x060074C8 RID: 29896 RVA: 0x001C641D File Offset: 0x001C461D
		public virtual void OnNonHoverted()
		{
		}

		// Token: 0x060074C9 RID: 29897 RVA: 0x001C641F File Offset: 0x001C461F
		public virtual void OnItemLeave(object userData)
		{
			if (this.mHovered.Count == 0)
			{
				return;
			}
			this.mHovered.Remove(userData);
			if (this.mHovered.Count == 0)
			{
				this.OnNonHoverted();
			}
		}

		// Token: 0x060074CA RID: 29898 RVA: 0x001C644F File Offset: 0x001C464F
		public virtual void OnItemSelected(object userData)
		{
		}

		// Token: 0x060074CB RID: 29899 RVA: 0x001C6451 File Offset: 0x001C4651
		public virtual void OnItemHoverted(object userData)
		{
			this.mHovered.Add(userData);
		}

		// Token: 0x060074CC RID: 29900 RVA: 0x004545E0 File Offset: 0x004527E0
		public virtual GInterface164 InternalUpdateAxis(ref GameObject axisObject, AxisBase axisBase, ChartOrientation axisOrientation, bool isSubDiv, bool forceRecreate, double scrollOffset)
		{
			GInterface164 ginterface;
			if (!(axisObject == null) && !forceRecreate && !this.CanvasChanged)
			{
				if (this.IsUnderCanvas)
				{
					ginterface = axisObject.GetComponent<CanvasAxisGenerator>();
				}
				else
				{
					ginterface = axisObject.GetComponent<AxisGenerator>();
				}
			}
			else
			{
				GClass1664.SafeDestroy(axisObject);
				GameObject gameObject;
				if (this.IsUnderCanvas)
				{
					gameObject = GClass1664.smethod_1();
				}
				else
				{
					gameObject = GClass1664.smethod_2();
				}
				gameObject.transform.SetParent(base.transform, false);
				gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
				gameObject.transform.localRotation = Quaternion.identity;
				gameObject.transform.localPosition = default(Vector3);
				gameObject.layer = base.gameObject.layer;
				GClass1664.smethod_3(gameObject, this.hideHierarchy);
				axisObject = gameObject;
				if (this.IsUnderCanvas)
				{
					ginterface = gameObject.AddComponent<CanvasAxisGenerator>();
				}
				else
				{
					ginterface = gameObject.AddComponent<AxisGenerator>();
				}
			}
			ginterface.SetAxis(scrollOffset, this, axisBase, axisOrientation, isSubDiv);
			return ginterface;
		}

		// Token: 0x060074CD RID: 29901 RVA: 0x004546E0 File Offset: 0x004528E0
		public virtual void ValidateProperties()
		{
			if (this.mItemLabels != null)
			{
				this.mItemLabels.ValidateProperties();
			}
			if (this.mCategoryLabels != null)
			{
				this.mCategoryLabels.ValidateProperties();
			}
			if (this.mGroupLabels != null)
			{
				this.mGroupLabels.ValidateProperties();
			}
			if (this.mHorizontalAxis != null)
			{
				this.mHorizontalAxis.ValidateProperties();
			}
			if (this.mVerticalAxis != null)
			{
				this.mVerticalAxis.ValidateProperties();
			}
		}

		// Token: 0x060074CE RID: 29902 RVA: 0x0045476C File Offset: 0x0045296C
		public void GenerateAxis(bool force)
		{
			this.mAxis.Clear();
			if (this.mVerticalAxis)
			{
				double scrollOffset = this.GetScrollOffset(1);
				GInterface164 ginterface = this.InternalUpdateAxis(ref this.VerticalMainDevisions, this.mVerticalAxis, ChartOrientation.Vertical, false, force, scrollOffset);
				GInterface164 ginterface2 = this.InternalUpdateAxis(ref this.VerticalSubDevisions, this.mVerticalAxis, ChartOrientation.Vertical, true, force, scrollOffset);
				if (ginterface != null)
				{
					this.mAxis.Add(ginterface);
				}
				if (ginterface2 != null)
				{
					this.mAxis.Add(ginterface2);
				}
			}
			if (this.mHorizontalAxis)
			{
				double scrollOffset2 = this.GetScrollOffset(0);
				GInterface164 ginterface3 = this.InternalUpdateAxis(ref this.HorizontalMainDevisions, this.mHorizontalAxis, ChartOrientation.Horizontal, false, force, scrollOffset2);
				GInterface164 ginterface4 = this.InternalUpdateAxis(ref this.HorizontalSubDevisions, this.mHorizontalAxis, ChartOrientation.Horizontal, true, force, scrollOffset2);
				if (ginterface3 != null)
				{
					this.mAxis.Add(ginterface3);
				}
				if (ginterface4 != null)
				{
					this.mAxis.Add(ginterface4);
				}
			}
		}

		// Token: 0x14000175 RID: 373
		// (add) Token: 0x060074CF RID: 29903 RVA: 0x0045484C File Offset: 0x00452A4C
		// (remove) Token: 0x060074D0 RID: 29904 RVA: 0x00454884 File Offset: 0x00452A84
		public event Action Event_0
		{
			[CompilerGenerated]
			add
			{
				Action action = this.ChartGenerated;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.ChartGenerated, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.ChartGenerated;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.ChartGenerated, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x14000176 RID: 374
		// (add) Token: 0x060074D1 RID: 29905 RVA: 0x001C6460 File Offset: 0x001C4660
		// (remove) Token: 0x060074D2 RID: 29906 RVA: 0x001C6469 File Offset: 0x001C4669
		public event Action Generated
		{
			add
			{
				this.Event_0 += value;
			}
			remove
			{
				this.Event_0 -= value;
			}
		}

		// Token: 0x060074D3 RID: 29907 RVA: 0x001C6472 File Offset: 0x001C4672
		public void InternalItemSelected(object userData)
		{
			this.OnItemSelected(userData);
		}

		// Token: 0x060074D4 RID: 29908 RVA: 0x001C647B File Offset: 0x001C467B
		public void InternalItemLeave(object userData)
		{
			this.OnItemLeave(userData);
		}

		// Token: 0x060074D5 RID: 29909 RVA: 0x001C6484 File Offset: 0x001C4684
		public void InternalItemHovered(object userData)
		{
			this.OnItemHoverted(userData);
		}

		// Token: 0x060074D6 RID: 29910 RVA: 0x001C648D File Offset: 0x001C468D
		public void CallOnValidate()
		{
			this.OnValidate();
		}

		// Token: 0x1700105F RID: 4191
		// (get) Token: 0x060074D7 RID: 29911 RVA: 0x001C6495 File Offset: 0x001C4695
		// (set) Token: 0x060074D8 RID: 29912 RVA: 0x004548BC File Offset: 0x00452ABC
		public ItemLabels ItemLabels
		{
			get
			{
				return this.mItemLabels;
			}
			set
			{
				if (this.mItemLabels != null)
				{
					((IInternalSettings)this.mItemLabels).InternalOnDataUpdate -= this.mGroupLabels_InternalOnDataUpdate;
					((IInternalSettings)this.mItemLabels).InternalOnDataChanged -= this.mGroupLabels_InternalOnDataChanged;
				}
				this.mItemLabels = value;
				if (this.mItemLabels != null)
				{
					((IInternalSettings)this.mItemLabels).InternalOnDataUpdate += this.mGroupLabels_InternalOnDataUpdate;
					((IInternalSettings)this.mItemLabels).InternalOnDataChanged += this.mGroupLabels_InternalOnDataChanged;
				}
				this.OnLabelSettingsSet();
			}
		}

		// Token: 0x17001060 RID: 4192
		// (get) Token: 0x060074D9 RID: 29913 RVA: 0x001C649D File Offset: 0x001C469D
		// (set) Token: 0x060074DA RID: 29914 RVA: 0x00454950 File Offset: 0x00452B50
		public VerticalAxis VerticalAxis
		{
			get
			{
				return this.mVerticalAxis;
			}
			set
			{
				if (this.mVerticalAxis != null)
				{
					((IInternalSettings)this.mVerticalAxis).InternalOnDataChanged -= this.mHorizontalAxis_InternalOnDataUpdate;
					((IInternalSettings)this.mVerticalAxis).InternalOnDataUpdate -= this.mHorizontalAxis_InternalOnDataUpdate;
				}
				this.mVerticalAxis = value;
				if (this.mVerticalAxis != null)
				{
					((IInternalSettings)this.mVerticalAxis).InternalOnDataChanged += this.mHorizontalAxis_InternalOnDataUpdate;
					((IInternalSettings)this.mVerticalAxis).InternalOnDataUpdate += this.mHorizontalAxis_InternalOnDataUpdate;
				}
				this.OnAxisValuesChanged();
			}
		}

		// Token: 0x17001061 RID: 4193
		// (get) Token: 0x060074DB RID: 29915 RVA: 0x001C64A5 File Offset: 0x001C46A5
		// (set) Token: 0x060074DC RID: 29916 RVA: 0x004549E4 File Offset: 0x00452BE4
		public HorizontalAxis HorizontalAxis
		{
			get
			{
				return this.mHorizontalAxis;
			}
			set
			{
				if (this.mHorizontalAxis != null)
				{
					((IInternalSettings)this.mHorizontalAxis).InternalOnDataChanged -= this.mHorizontalAxis_InternalOnDataUpdate;
					((IInternalSettings)this.mHorizontalAxis).InternalOnDataUpdate -= this.mHorizontalAxis_InternalOnDataUpdate;
				}
				this.mHorizontalAxis = value;
				if (this.mHorizontalAxis != null)
				{
					((IInternalSettings)this.mHorizontalAxis).InternalOnDataChanged += this.mHorizontalAxis_InternalOnDataUpdate;
					((IInternalSettings)this.mHorizontalAxis).InternalOnDataUpdate += this.mHorizontalAxis_InternalOnDataUpdate;
				}
				this.OnAxisValuesChanged();
			}
		}

		// Token: 0x17001062 RID: 4194
		// (get) Token: 0x060074DD RID: 29917 RVA: 0x001C64AD File Offset: 0x001C46AD
		// (set) Token: 0x060074DE RID: 29918 RVA: 0x00454A78 File Offset: 0x00452C78
		public CategoryLabels CategoryLabels
		{
			get
			{
				return this.mCategoryLabels;
			}
			set
			{
				if (this.mCategoryLabels != null)
				{
					((IInternalSettings)this.mCategoryLabels).InternalOnDataUpdate -= this.mGroupLabels_InternalOnDataUpdate;
					((IInternalSettings)this.mCategoryLabels).InternalOnDataChanged -= this.mGroupLabels_InternalOnDataChanged;
				}
				this.mCategoryLabels = value;
				if (this.mCategoryLabels != null)
				{
					((IInternalSettings)this.mCategoryLabels).InternalOnDataUpdate += this.mGroupLabels_InternalOnDataUpdate;
					((IInternalSettings)this.mCategoryLabels).InternalOnDataChanged += this.mGroupLabels_InternalOnDataChanged;
				}
				this.OnLabelSettingsSet();
			}
		}

		// Token: 0x17001063 RID: 4195
		// (get) Token: 0x060074DF RID: 29919 RVA: 0x001C64B5 File Offset: 0x001C46B5
		// (set) Token: 0x060074E0 RID: 29920 RVA: 0x00454B0C File Offset: 0x00452D0C
		public GroupLabels GroupLabels
		{
			get
			{
				return this.mGroupLabels;
			}
			set
			{
				if (this.mGroupLabels != null)
				{
					((IInternalSettings)this.mGroupLabels).InternalOnDataUpdate -= this.mGroupLabels_InternalOnDataUpdate;
					((IInternalSettings)this.mGroupLabels).InternalOnDataChanged -= this.mGroupLabels_InternalOnDataChanged;
				}
				this.mGroupLabels = value;
				if (this.mGroupLabels != null)
				{
					((IInternalSettings)this.mGroupLabels).InternalOnDataUpdate += this.mGroupLabels_InternalOnDataUpdate;
					((IInternalSettings)this.mGroupLabels).InternalOnDataChanged += this.mGroupLabels_InternalOnDataChanged;
				}
				this.OnLabelSettingsSet();
			}
		}

		// Token: 0x17001064 RID: 4196
		// (get) Token: 0x060074E1 RID: 29921 RVA: 0x001C64BD File Offset: 0x001C46BD
		public TextController InternalTextController
		{
			get
			{
				return this.TextController;
			}
		}

		// Token: 0x17001065 RID: 4197
		// (get) Token: 0x060074E2 RID: 29922 RVA: 0x001C64C5 File Offset: 0x001C46C5
		public Camera InternalTextCamera
		{
			get
			{
				return this.TextCameraLink;
			}
		}

		// Token: 0x17001066 RID: 4198
		// (get) Token: 0x060074E3 RID: 29923 RVA: 0x001C64CD File Offset: 0x001C46CD
		public float InternalTextIdleDistance
		{
			get
			{
				return this.TextIdleDistanceLink;
			}
		}

		// Token: 0x060074E4 RID: 29924 RVA: 0x001C64D5 File Offset: 0x001C46D5
		public bool InternalHasValues(AxisBase axis)
		{
			return this.HasValues(axis);
		}

		// Token: 0x060074E5 RID: 29925 RVA: 0x001C64DE File Offset: 0x001C46DE
		public double InternalMaxValue(AxisBase axis)
		{
			return this.MaxValue(axis);
		}

		// Token: 0x060074E6 RID: 29926 RVA: 0x001C64E7 File Offset: 0x001C46E7
		public double InternalMinValue(AxisBase axis)
		{
			return this.MinValue(axis);
		}

		// Token: 0x17001067 RID: 4199
		// (get) Token: 0x060074E7 RID: 29927 RVA: 0x001C64F0 File Offset: 0x001C46F0
		public float InternalTotalDepth
		{
			get
			{
				return this.TotalDepthLink;
			}
		}

		// Token: 0x17001068 RID: 4200
		// (get) Token: 0x060074E8 RID: 29928 RVA: 0x001C64F8 File Offset: 0x001C46F8
		public float InternalTotalWidth
		{
			get
			{
				return this.TotalWidthLink;
			}
		}

		// Token: 0x17001069 RID: 4201
		// (get) Token: 0x060074E9 RID: 29929 RVA: 0x001C6500 File Offset: 0x001C4700
		public float InternalTotalHeight
		{
			get
			{
				return this.TotalHeightLink;
			}
		}

		// Token: 0x1700106A RID: 4202
		// (get) Token: 0x060074EA RID: 29930
		public abstract bool SupportsCategoryLabels { get; }

		// Token: 0x1700106B RID: 4203
		// (get) Token: 0x060074EB RID: 29931
		public abstract bool SupportsItemLabels { get; }

		// Token: 0x1700106C RID: 4204
		// (get) Token: 0x060074EC RID: 29932
		public abstract bool SupportsGroupLables { get; }

		// Token: 0x1700106D RID: 4205
		// (get) Token: 0x060074ED RID: 29933 RVA: 0x001C6508 File Offset: 0x001C4708
		public bool InternalSupportsCategoryLables
		{
			get
			{
				return this.SupportsCategoryLabels;
			}
		}

		// Token: 0x1700106E RID: 4206
		// (get) Token: 0x060074EE RID: 29934 RVA: 0x001C6510 File Offset: 0x001C4710
		public bool InternalSupportsGroupLabels
		{
			get
			{
				return this.SupportsGroupLables;
			}
		}

		// Token: 0x1700106F RID: 4207
		// (get) Token: 0x060074EF RID: 29935 RVA: 0x001C6518 File Offset: 0x001C4718
		public bool InternalSupportsItemLabels
		{
			get
			{
				return this.SupportsItemLabels;
			}
		}

		// Token: 0x060074F0 RID: 29936 RVA: 0x00454BA0 File Offset: 0x00452DA0
		public AnyChart()
		{
		}

		// Token: 0x04006465 RID: 25701
		private bool mGenerating;

		// Token: 0x04006466 RID: 25702
		private Dictionary<int, string> mHorizontalValueToStringMap = new Dictionary<int, string>();

		// Token: 0x04006467 RID: 25703
		private Dictionary<int, string> mVerticalValueToStringMap = new Dictionary<int, string>();

		// Token: 0x04006468 RID: 25704
		[SerializeField]
		private bool keepOrthoSize;

		// Token: 0x04006469 RID: 25705
		[SerializeField]
		private bool vRSpaceText;

		// Token: 0x0400646A RID: 25706
		[SerializeField]
		private float vRSpaceScale = 0.1f;

		// Token: 0x0400646B RID: 25707
		private HashSet<object> mHovered = new HashSet<object>();

		// Token: 0x0400646E RID: 25710
		protected ItemLabels mItemLabels;

		// Token: 0x0400646F RID: 25711
		protected VerticalAxis mVerticalAxis;

		// Token: 0x04006470 RID: 25712
		protected HorizontalAxis mHorizontalAxis;

		// Token: 0x04006471 RID: 25713
		protected CategoryLabels mCategoryLabels;

		// Token: 0x04006472 RID: 25714
		protected GroupLabels mGroupLabels;

		// Token: 0x04006473 RID: 25715
		protected GameObject VerticalMainDevisions;

		// Token: 0x04006474 RID: 25716
		protected GameObject VerticalSubDevisions;

		// Token: 0x04006475 RID: 25717
		protected GameObject HorizontalMainDevisions;

		// Token: 0x04006476 RID: 25718
		protected GameObject HorizontalSubDevisions;

		// Token: 0x04006477 RID: 25719
		private bool mGenerateOnNextUpdate;

		// Token: 0x04006478 RID: 25720
		protected bool hideHierarchy = true;

		// Token: 0x04006479 RID: 25721
		private List<GInterface164> mAxis = new List<GInterface164>();

		// Token: 0x0400647B RID: 25723
		[CompilerGenerated]
		private Action ChartGenerated;
	}
}
