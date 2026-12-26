// dnSpy decompiler from Assembly-CSharp.dll class: Joystick
using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Joystick : MonoBehaviour, IDragHandler, IPointerUpHandler, IPointerDownHandler, IEventSystemHandler
{
	public float Horizontal
	{
		get
		{
			return this.inputVector.x;
		}
	}

	public float Vertical
	{
		get
		{
			return this.inputVector.y;
		}
	}

	public Vector2 Direction
	{
		get
		{
			return new Vector2(this.Horizontal, this.Vertical);
		}
	}

	public virtual void OnDrag(PointerEventData eventData)
	{
	}

	public virtual void OnPointerDown(PointerEventData eventData)
	{
	}

	public virtual void OnPointerUp(PointerEventData eventData)
	{
	}

	protected void ClampJoystick()
	{
		if (this.joystickMode == JoystickMode.Horizontal)
		{
			this.inputVector = new Vector2(this.inputVector.x, 0f);
		}
		if (this.joystickMode == JoystickMode.Vertical)
		{
			this.inputVector = new Vector2(0f, this.inputVector.y);
		}
	}

	[Header("Options")]
	[Range(0f, 2f)]
	public float handleLimit = 1f;

	public JoystickMode joystickMode;

	protected Vector2 inputVector = Vector2.zero;

	[Header("Components")]
	public RectTransform background;

	public RectTransform handle;
}
