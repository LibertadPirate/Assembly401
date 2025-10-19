using System;
using System.Collections.Generic;
using EFT.Game.Spawning;
using UnityEngine;

// Token: 0x02000847 RID: 2119
public class SpawnResultDebug : MonoBehaviour
{
	// Token: 0x06004493 RID: 17555 RVA: 0x001A54DC File Offset: 0x001A36DC
	public void Init(LocalGameLoggerClass.GClass1886 data)
	{
		this.gclass1886_0 = data;
		this.espawnCategory_0 = data.Category;
		base.transform.position = data.Position;
		this.UpdateDistances();
	}

	// Token: 0x06004494 RID: 17556 RVA: 0x001A5508 File Offset: 0x001A3708
	public void UpdateDistances()
	{
		this.method_0();
		this.UpdateNearestSpawnPoint();
	}

	// Token: 0x06004495 RID: 17557 RVA: 0x0037D50C File Offset: 0x0037B70C
	public void UpdateNearestSpawnPoint()
	{
		SpawnPointMarker[] array = UnityEngine.Object.FindObjectsOfType<SpawnPointMarker>();
		float num = float.MaxValue;
		SpawnPointMarker spawnPointMarker = null;
		foreach (SpawnPointMarker spawnPointMarker2 in array)
		{
			if (!(spawnPointMarker2.GetComponent<SphereCollider>() == null))
			{
				float num2 = Vector3.Distance(base.transform.position, spawnPointMarker2.transform.position);
				if (num2 < num)
				{
					num = num2;
					spawnPointMarker = spawnPointMarker2;
				}
			}
		}
		if (spawnPointMarker != null)
		{
			this.NearestSpawnPoint = spawnPointMarker;
			SphereCollider component = spawnPointMarker.GetComponent<SphereCollider>();
			if (component != null)
			{
				this.NearestSpawnPointInfo = string.Format("Расстояние: {0:F1}м, Радиус: {1:F1}м", num, component.radius);
				this.SpawnPointDistance = component.radius;
				this.NearestSpawnPointDistance = num;
				return;
			}
		}
		else
		{
			this.NearestSpawnPoint = null;
			this.NearestSpawnPointInfo = "Не найден";
		}
	}

	// Token: 0x06004496 RID: 17558 RVA: 0x0037D5E0 File Offset: 0x0037B7E0
	public void method_0()
	{
		if (this.gclass1886_0 != null && this.gclass1886_0.Bots != null)
		{
			this.BotDistances.Clear();
			foreach (LocalGameLoggerClass.GClass1887 gclass in this.gclass1886_0.Bots)
			{
				this.BotDistances.Add(new BotDistanceInfo
				{
					BotPosition = gclass.Position,
					Distance = Vector3.Distance(base.transform.position, gclass.Position),
					Side = gclass.Side
				});
			}
			return;
		}
	}

	// Token: 0x06004497 RID: 17559 RVA: 0x0037D670 File Offset: 0x0037B870
	public void OnDrawGizmosSelected()
	{
		float a = 0.9f;
		ESpawnCategory espawnCategory = this.espawnCategory_0;
		switch (espawnCategory)
		{
		case ESpawnCategory.Player:
			Gizmos.color = new Color(0.9f, 0.4f, 0.2f, a);
			goto IL_DD;
		case ESpawnCategory.Bot:
			Gizmos.color = new Color(0.4f, 0.9f, 0.2f, a);
			goto IL_DD;
		case (ESpawnCategory)3:
			break;
		case ESpawnCategory.Boss:
			Gizmos.color = new Color(0.2f, 0.4f, 0.9f, a);
			goto IL_DD;
		default:
			if (espawnCategory == ESpawnCategory.Coop)
			{
				Gizmos.color = new Color(0f, 0f, 0f, a);
				goto IL_DD;
			}
			if (espawnCategory == ESpawnCategory.BotPmc)
			{
				Gizmos.color = new Color(0.2f, 0.8f, 0.9f, a);
				goto IL_DD;
			}
			break;
		}
		Gizmos.color = new Color(0.4f, 0.4f, 0.4f, 0.5f);
		IL_DD:
		GClass850.DrawCube(base.transform.position + Vector3.up * 150f * 0.5f, base.transform.rotation, new Vector3(0.7f, 150f, 0.7f));
		if (this.gclass1886_0 == null)
		{
			return;
		}
		if (this.NearestSpawnPoint != null)
		{
			Gizmos.color = Color.magenta;
			GClass850.DrawCube(this.NearestSpawnPoint.transform.position + Vector3.up * 50f * 0.5f, this.NearestSpawnPoint.transform.rotation, new Vector3(0.7f, 50f, 0.7f));
		}
		Gizmos.color = Color.yellow;
		foreach (LocalGameLoggerClass.GClass1887 gclass in this.gclass1886_0.Bots)
		{
			Gizmos.DrawLine(gclass.Position, this.gclass1886_0.Position);
			Gizmos.DrawSphere(gclass.Position, 1f);
		}
		Gizmos.color = Color.red;
		foreach (LocalGameLoggerClass.GClass1887 gclass2 in this.gclass1886_0.Players)
		{
			Gizmos.DrawLine(gclass2.Position, this.gclass1886_0.Position);
			Gizmos.DrawSphere(gclass2.Position, 1f);
		}
	}

	// Token: 0x06004498 RID: 17560 RVA: 0x0037D8B8 File Offset: 0x0037BAB8
	public void OnGUI()
	{
		if (this.gclass1886_0 == null || this.gclass1886_0.Bots == null)
		{
			return;
		}
		Camera current = Camera.current;
		if (current == null)
		{
			return;
		}
		foreach (LocalGameLoggerClass.GClass1887 gclass in this.gclass1886_0.Bots)
		{
			Vector3 vector = current.WorldToScreenPoint(gclass.Position);
			if (vector.z >= 0f)
			{
				float num = Vector3.Distance(base.transform.position, gclass.Position);
				string text = string.Format("Расстояние до бота: {0:F1}м", num);
				GUIStyle guistyle = new GUIStyle();
				guistyle.normal.textColor = Color.yellow;
				guistyle.fontSize = 12;
				guistyle.alignment = TextAnchor.MiddleCenter;
				Vector2 vector2 = guistyle.CalcSize(new GUIContent(text));
				GUI.Label(new Rect(vector.x - vector2.x / 2f, (float)Screen.height - vector.y - vector2.y / 2f, vector2.x, vector2.y), text, guistyle);
			}
		}
	}

	// Token: 0x04003835 RID: 14389
	private ESpawnCategory espawnCategory_0;

	// Token: 0x04003836 RID: 14390
	private LocalGameLoggerClass.GClass1886 gclass1886_0;

	// Token: 0x04003837 RID: 14391
	public List<BotDistanceInfo> BotDistances = new List<BotDistanceInfo>();

	// Token: 0x04003838 RID: 14392
	public SpawnPointMarker NearestSpawnPoint;

	// Token: 0x04003839 RID: 14393
	public float NearestSpawnPointDistance = -1f;

	// Token: 0x0400383A RID: 14394
	public float SpawnPointDistance;

	// Token: 0x0400383B RID: 14395
	public string NearestSpawnPointInfo;
}
