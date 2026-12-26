// dnSpy decompiler from Assembly-CSharp.dll class: ProBuilder2.Examples.CameraControls
using System;
using UnityEngine;

namespace ProBuilder2.Examples
{
	public class CameraControls : MonoBehaviour
	{
		private void Start()
		{
			this.distance = Vector3.Distance(base.transform.position, Vector3.zero);
		}

		private void LateUpdate()
		{
			Vector3 eulerAngles = base.transform.localRotation.eulerAngles;
			eulerAngles.z = 0f;
			if (Input.GetMouseButton(0))
			{
				float axis = UnityEngine.Input.GetAxis("Mouse X");
				float num = -Input.GetAxis("Mouse Y");
				eulerAngles.x += num * this.orbitSpeed;
				eulerAngles.y += axis * this.orbitSpeed;
				this.dir.x = axis;
				this.dir.y = num;
				this.dir.Normalize();
			}
			else
			{
				eulerAngles.y += Time.deltaTime * this.idleRotation * this.dir.x;
				eulerAngles.x += Time.deltaTime * Mathf.PerlinNoise(Time.time, 0f) * this.idleRotation * this.dir.y;
			}
			base.transform.localRotation = Quaternion.Euler(eulerAngles);
			base.transform.position = base.transform.localRotation * (Vector3.forward * -this.distance);
			if (UnityEngine.Input.GetAxis("Mouse ScrollWheel") != 0f)
			{
				float axis2 = UnityEngine.Input.GetAxis("Mouse ScrollWheel");
				this.distance -= axis2 * (this.distance / 40f) * (this.zoomSpeed * 1000f) * Time.deltaTime;
				this.distance = Mathf.Clamp(this.distance, 10f, 40f);
				base.transform.position = base.transform.localRotation * (Vector3.forward * -this.distance);
			}
		}

		private const string INPUT_MOUSE_SCROLLWHEEL = "Mouse ScrollWheel";

		private const string INPUT_MOUSE_X = "Mouse X";

		private const string INPUT_MOUSE_Y = "Mouse Y";

		private const float MIN_CAM_DISTANCE = 10f;

		private const float MAX_CAM_DISTANCE = 40f;

		[Range(2f, 15f)]
		public float orbitSpeed = 6f;

		[Range(0.3f, 2f)]
		public float zoomSpeed = 0.8f;

		private float distance;

		public float idleRotation = 1f;

		private Vector2 dir = new Vector2(0.8f, 0.2f);
	}
}
