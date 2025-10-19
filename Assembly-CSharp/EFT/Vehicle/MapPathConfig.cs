using System;
using System.Collections.Generic;
using BezierSplineTools;
using UnityEngine;

namespace EFT.Vehicle
{
	// Token: 0x02001B5D RID: 7005
	[ExecuteInEditMode]
	[Serializable]
	public class MapPathConfig : MonoBehaviour
	{
		// Token: 0x0600D50E RID: 54542 RVA: 0x0020501F File Offset: 0x0020321F
		public void DeletePartSpline(PathSpline pathSpline)
		{
			if (this.PathSplines.Contains(pathSpline))
			{
				this.PathSplines.Remove(pathSpline);
				UnityEngine.Object.DestroyImmediate(pathSpline.gameObject);
			}
		}

		// Token: 0x0600D50F RID: 54543 RVA: 0x00573BF0 File Offset: 0x00571DF0
		public PathSpline CreateNewPathSpline()
		{
			GameObject gameObject = new GameObject("Path Spline");
			gameObject.transform.parent = base.transform;
			BezierSpline spline = gameObject.AddComponent<BezierSpline>();
			PathSpline pathSpline = gameObject.AddComponent<PathSpline>();
			pathSpline.spline = spline;
			return pathSpline;
		}

		// Token: 0x0600D510 RID: 54544 RVA: 0x00573C2C File Offset: 0x00571E2C
		public PathSpline AddNewPartSpline()
		{
			PathSpline pathSpline = this.CreateNewPathSpline();
			this.PathSplines.Add(pathSpline);
			return pathSpline;
		}

		// Token: 0x0600D511 RID: 54545 RVA: 0x00205047 File Offset: 0x00203247
		public void DeletePathDestination(PathDestination pathDestination)
		{
			if (this.PathDestinations.Contains(pathDestination))
			{
				this.PathDestinations.Remove(pathDestination);
				UnityEngine.Object.DestroyImmediate(pathDestination.gameObject);
			}
		}

		// Token: 0x0600D512 RID: 54546 RVA: 0x00573C50 File Offset: 0x00571E50
		public PathDestination AddNewPathDestination()
		{
			PathDestination pathDestination = new GameObject("Path Destination")
			{
				transform = 
				{
					parent = base.transform
				}
			}.AddComponent<PathDestination>();
			this.PathDestinations.Add(pathDestination);
			return pathDestination;
		}

		// Token: 0x0600D513 RID: 54547 RVA: 0x00573C8C File Offset: 0x00571E8C
		public Dictionary<string, PathPartBase> GetPathParts(List<string> partsID)
		{
			Dictionary<string, PathPartBase> dictionary = new Dictionary<string, PathPartBase>();
			string text = string.Empty;
			foreach (string text2 in partsID)
			{
				if (!string.IsNullOrEmpty(text))
				{
					PathSpline pathSplineByPoints = this.GetPathSplineByPoints(text, text2);
					if (pathSplineByPoints != null && !dictionary.ContainsKey(text2))
					{
						dictionary.Add(pathSplineByPoints.id, pathSplineByPoints);
					}
				}
				PathPartBase partPathByID = this.GetPartPathByID(text2);
				if (partPathByID != null && !dictionary.ContainsKey(text2))
				{
					dictionary.Add(text2, partPathByID);
				}
				text = text2;
			}
			return dictionary;
		}

		// Token: 0x0600D514 RID: 54548 RVA: 0x00573D3C File Offset: 0x00571F3C
		public PathPartBase GetPartPathByID(string id)
		{
			foreach (PathDestination pathDestination in this.PathDestinations)
			{
				if (pathDestination.id == id)
				{
					return pathDestination;
				}
			}
			foreach (PathSpline pathSpline in this.PathSplines)
			{
				if (pathSpline.id == id)
				{
					return pathSpline;
				}
			}
			return null;
		}

		// Token: 0x0600D515 RID: 54549 RVA: 0x00573DF0 File Offset: 0x00571FF0
		public PathSpline GetPathSplineByPoints(string currentDestinationPointID, string targetDestinationPointID)
		{
			string b = this.MakePathSplineIDByPoints(currentDestinationPointID, targetDestinationPointID);
			string b2 = this.MakePathSplineIDByPoints(targetDestinationPointID, currentDestinationPointID);
			foreach (PathSpline pathSpline in this.PathSplines)
			{
				if (pathSpline.id == b || pathSpline.id == b2)
				{
					return pathSpline;
				}
			}
			return null;
		}

		// Token: 0x0600D516 RID: 54550 RVA: 0x0020506F File Offset: 0x0020326F
		public string MakePathSplineIDByPoints(string p1ID, string p2ID)
		{
			return "s_" + p1ID + "_" + p2ID;
		}

		// Token: 0x0600D517 RID: 54551 RVA: 0x00205082 File Offset: 0x00203282
		public void SetMapPathConfigsFromServerData(BTRMapPath pathConfig)
		{
			this.PathsConfiguration = pathConfig;
		}

		// Token: 0x0400A44C RID: 42060
		public BTRMapPath PathsConfiguration;

		// Token: 0x0400A44D RID: 42061
		public List<PathSpline> PathSplines = new List<PathSpline>();

		// Token: 0x0400A44E RID: 42062
		public List<PathDestination> PathDestinations = new List<PathDestination>();

		// Token: 0x0400A44F RID: 42063
		public Vector3 DepotPosition = new Vector3(1000f, 0f, 1000f);
	}
}
