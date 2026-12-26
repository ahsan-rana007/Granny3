// dnSpy decompiler from Assembly-CSharp.dll class: FixedTouchField
using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class FixedTouchField : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IEventSystemHandler
{
	private void Start()
	{
	}

	private void Update()
	{
		if (this.Pressed)
		{
			if (this.PointerId >= 0 && this.PointerId < Input.touches.Length)
			{
				this.TouchDist = Input.touches[this.PointerId].position - this.PointerOld;
				this.PointerOld = Input.touches[this.PointerId].position;
			}
			else
			{
				this.TouchDist = new Vector2(UnityEngine.Input.mousePosition.x, UnityEngine.Input.mousePosition.y) - this.PointerOld;
				this.PointerOld = UnityEngine.Input.mousePosition;
			}
		}
		else
		{
			this.TouchDist = default(Vector2);
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		this.Pressed = true;
		this.PointerId = eventData.pointerId;
		this.PointerOld = eventData.position;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		this.Pressed = false;
	}

	[HideInInspector]
	public Vector2 TouchDist;

	[HideInInspector]
	public Vector2 PointerOld;

	[HideInInspector]
	protected int PointerId;

	[HideInInspector]
	public bool Pressed;
}
