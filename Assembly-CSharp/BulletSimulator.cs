using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.Ballistics;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020006EB RID: 1771
public class BulletSimulator : MonoBehaviour
{
	// Token: 0x06003A66 RID: 14950 RVA: 0x00353604 File Offset: 0x00351804
	public Task Start()
	{
		BulletSimulator.Struct91 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.bulletSimulator_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BulletSimulator.Struct91>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06003A67 RID: 14951 RVA: 0x00353648 File Offset: 0x00351848
	public void method_0()
	{
		this.gameObject_0 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
		this.gameObject_0.transform.position = base.transform.position;
		this.gameObject_0.GetComponentInChildren<MeshRenderer>().material.color = Color.red;
	}

	// Token: 0x06003A68 RID: 14952 RVA: 0x00353698 File Offset: 0x00351898
	public static Task smethod_0()
	{
		BulletSimulator.Struct90 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BulletSimulator.Struct90>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06003A69 RID: 14953 RVA: 0x003536D4 File Offset: 0x003518D4
	public void method_1()
	{
		Canvas canvas = new GameObject("BulletSimulator Canvas").AddComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceCamera;
		Text text = new GameObject("bullet distance Info").AddComponent<Text>();
		text.transform.SetParent(canvas.transform);
		text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
		text.color = Color.green;
		text.horizontalOverflow = HorizontalWrapMode.Overflow;
		text.verticalOverflow = VerticalWrapMode.Overflow;
		text.rectTransform.anchorMin = new Vector2(0.7f, 0f);
		text.rectTransform.anchorMax = new Vector2(1f, 0.5f);
		text.rectTransform.offsetMax = Vector2.zero;
		text.rectTransform.offsetMin = Vector2.zero;
		this.text_0 = text;
	}

	// Token: 0x06003A6A RID: 14954 RVA: 0x0019E31E File Offset: 0x0019C51E
	public void method_2()
	{
		this.ballisticsCalculator_0 = BallisticsCalculator.Create(base.gameObject, 0, new GDelegate64(this.OnShotFinishedHandler), true);
	}

	// Token: 0x06003A6B RID: 14955 RVA: 0x003537A0 File Offset: 0x003519A0
	public void SimulateShot()
	{
		Debug.Log("Shot started");
		this.eftBulletClass = this.ballisticsCalculator_0.CreateShot(this.Ammo, base.transform.position, base.transform.forward, 1, null, null, 1f, 0);
		this.ballisticsCalculator_0.SimulateShot(this.eftBulletClass, this.SimulationTime, this.SimulationStep);
	}

	// Token: 0x06003A6C RID: 14956 RVA: 0x0019E33F File Offset: 0x0019C53F
	public void OnShotFinishedHandler(EftBulletClass shot)
	{
		Debug.Log("ShotFinished");
	}

	// Token: 0x06003A6D RID: 14957 RVA: 0x0019E34B File Offset: 0x0019C54B
	public void Update()
	{
		if (this.eftBulletClass == null)
		{
			return;
		}
		this.method_4();
		this.method_6();
	}

	// Token: 0x06003A6E RID: 14958 RVA: 0x0035380C File Offset: 0x00351A0C
	public void method_3()
	{
		if (this.eftBulletClass == null)
		{
			this.gameObject_0.SetActive(false);
			return;
		}
		this.gameObject_0.SetActive(true);
		this.gameObject_0.transform.position = base.transform.position + base.transform.forward * this.CurrentDistance;
		List<Vector3> positionHistory = this.eftBulletClass.PositionHistory;
		int num = 0;
		while (num < positionHistory.Count && Vector3.Dot(positionHistory[num], base.transform.forward) <= this.CurrentDistance)
		{
			num++;
		}
		if (num == 0)
		{
			this.gameObject_0.transform.position = positionHistory[num];
		}
		else if (num == positionHistory.Count)
		{
			this.gameObject_0.transform.position = positionHistory[positionHistory.Count - 1];
		}
		else
		{
			Vector3 vector = positionHistory[num - 1];
			Vector3 lhs = positionHistory[num];
			float num2 = Vector3.Dot(lhs, base.transform.forward) - Vector3.Dot(vector, base.transform.forward);
			float num3 = (this.CurrentDistance - Vector3.Dot(vector, base.transform.forward)) / num2 * (Vector3.Dot(lhs, base.transform.up) - Vector3.Dot(vector, base.transform.up));
			this.gameObject_0.transform.position = new Vector3(base.transform.position.x, vector.y + num3, this.CurrentDistance);
		}
		float d = Vector3.Distance(this.gameObject_0.transform.position, base.transform.position) * this.MarkerScaleStep;
		this.gameObject_0.transform.localScale = d * Vector3.one;
	}

	// Token: 0x06003A6F RID: 14959 RVA: 0x003539EC File Offset: 0x00351BEC
	public void method_4()
	{
		if (Input.GetKey(KeyCode.UpArrow))
		{
			this.method_5(Mathf.Min(this.CurrentDistance + this.DistanceStep, this.MaxDistance));
			return;
		}
		if (Input.GetKey(KeyCode.DownArrow))
		{
			this.method_5(Mathf.Max(0f, this.CurrentDistance - this.DistanceStep));
			return;
		}
		if (Input.GetKeyDown(KeyCode.Space))
		{
			this.SimulateShot();
			this.method_3();
		}
	}

	// Token: 0x06003A70 RID: 14960 RVA: 0x0019E362 File Offset: 0x0019C562
	public void method_5(float value)
	{
		this.CurrentDistance = value;
		this.method_3();
	}

	// Token: 0x06003A71 RID: 14961 RVA: 0x00353A64 File Offset: 0x00351C64
	public void method_6()
	{
		this.text_0.text = string.Concat(new string[]
		{
			"Distance: ",
			(Vector3.Dot(this.gameObject_0.transform.position, base.transform.forward) - base.transform.position.z).ToString(),
			" m\nHeight: ",
			(Vector3.Dot(this.gameObject_0.transform.position, base.transform.up) - base.transform.position.y).ToString(),
			" m\nTarget scale: ",
			this.gameObject_0.transform.localScale.x.ToString()
		});
	}

	// Token: 0x06003A72 RID: 14962 RVA: 0x00353B38 File Offset: 0x00351D38
	public void OnDrawGizmos()
	{
		if (GClass842.DisabledForNow)
		{
			return;
		}
		Gizmos.color = Color.magenta;
		if (this.eftBulletClass != null)
		{
			List<Vector3> positionHistory = this.eftBulletClass.PositionHistory;
			for (int i = 1; i < positionHistory.Count; i++)
			{
				Gizmos.DrawLine(positionHistory[i - 1], positionHistory[i]);
			}
		}
	}

	// Token: 0x04002EC4 RID: 11972
	private BallisticsCalculator ballisticsCalculator_0;

	// Token: 0x04002EC5 RID: 11973
	private EftBulletClass eftBulletClass;

	// Token: 0x04002EC6 RID: 11974
	private Text text_0;

	// Token: 0x04002EC7 RID: 11975
	[Header("Ammo data")]
	public AmmoTemplate AmmoTemplate;

	// Token: 0x04002EC8 RID: 11976
	public AmmoItemClass Ammo;

	// Token: 0x04002EC9 RID: 11977
	[Header("Aiming data")]
	public float MaxDistance = 2000f;

	// Token: 0x04002ECA RID: 11978
	public float CurrentDistance = 10f;

	// Token: 0x04002ECB RID: 11979
	public float DistanceStep = 5f;

	// Token: 0x04002ECC RID: 11980
	[Header("Simulation data")]
	public float SimulationStep = 1E-05f;

	// Token: 0x04002ECD RID: 11981
	public float SimulationTime = 4f;

	// Token: 0x04002ECE RID: 11982
	public float MarkerScaleStep = 0.003f;

	// Token: 0x04002ECF RID: 11983
	private GameObject gameObject_0;
}
