using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005B9 RID: 1465
public class GameObjectsToggleByDistance : MonoBehaviour
{
	// Token: 0x06003000 RID: 12288 RVA: 0x00332980 File Offset: 0x00330B80
	public void Awake()
	{
		this.float_0 = this.distanceForToggle * this.distanceForToggle;
		foreach (GameObject gameObject in this.objectsForToggle)
		{
			this.list_0.Add(gameObject.transform);
		}
		if (this.autoStart)
		{
			this.method_0(true);
		}
	}

	// Token: 0x06003001 RID: 12289 RVA: 0x001966B9 File Offset: 0x001948B9
	public void OnDisable()
	{
		this.method_0(false);
	}

	// Token: 0x06003002 RID: 12290 RVA: 0x001966C2 File Offset: 0x001948C2
	public void OnDestroy()
	{
		this.method_0(false);
	}

	// Token: 0x06003003 RID: 12291 RVA: 0x001966CB File Offset: 0x001948CB
	public void ToggleCheck(bool toggle)
	{
		this.method_0(toggle);
	}

	// Token: 0x06003004 RID: 12292 RVA: 0x00332A00 File Offset: 0x00330C00
	public void method_0(bool toggle)
	{
		if (toggle)
		{
			if (this.coroutine_0 == null)
			{
				this.coroutine_0 = base.StartCoroutine(this.method_1());
				return;
			}
		}
		else if (this.coroutine_0 != null)
		{
			base.StopCoroutine(this.coroutine_0);
			this.coroutine_0 = null;
			foreach (GameObject gameObject in this.objectsForToggle)
			{
				gameObject.SetActive(this.defaultObjectsState);
			}
		}
	}

	// Token: 0x06003005 RID: 12293 RVA: 0x001966D4 File Offset: 0x001948D4
	public IEnumerator method_1()
	{
		GameObjectsToggleByDistance.Class362 @class = new GameObjectsToggleByDistance.Class362(0);
		@class.gameObjectsToggleByDistance_0 = this;
		return @class;
	}

	// Token: 0x040025F3 RID: 9715
	[Tooltip("Default state of game objects enable or disable")]
	[SerializeField]
	private bool defaultObjectsState = true;

	// Token: 0x040025F4 RID: 9716
	[SerializeField]
	private List<GameObject> objectsForToggle = new List<GameObject>();

	// Token: 0x040025F5 RID: 9717
	[SerializeField]
	private Transform pointForCalculation;

	// Token: 0x040025F6 RID: 9718
	[SerializeField]
	private float distanceForToggle = 0.01f;

	// Token: 0x040025F7 RID: 9719
	[SerializeField]
	private bool autoStart;

	// Token: 0x040025F8 RID: 9720
	private Coroutine coroutine_0;

	// Token: 0x040025F9 RID: 9721
	private float float_0;

	// Token: 0x040025FA RID: 9722
	private List<Transform> list_0 = new List<Transform>();

	// Token: 0x040025FB RID: 9723
	private WaitForEndOfFrame waitForEndOfFrame_0 = new WaitForEndOfFrame();
}
