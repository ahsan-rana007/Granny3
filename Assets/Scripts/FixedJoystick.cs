// dnSpy decompiler from Assembly-CSharp.dll class: FixedJoystick
using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class FixedJoystick : Joystick
{
	private void Start()
	{
		this.joystickPosition = RectTransformUtility.WorldToScreenPoint(this.cam, this.background.position);
	}

	public override void OnDrag(PointerEventData eventData)
	{
		Vector2 a = eventData.position - this.joystickPosition;
		this.inputVector = ((a.magnitude <= this.background.sizeDelta.x / 2f) ? (a / (this.background.sizeDelta.x / 2f)) : a.normalized);
		base.ClampJoystick();
		this.handle.anchoredPosition = this.inputVector * this.background.sizeDelta.x / 2f * this.handleLimit;
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		this.OnDrag(eventData);
	}

	public override void OnPointerUp(PointerEventData eventData)
	{
		this.inputVector = Vector2.zero;
		this.handle.anchoredPosition = Vector2.zero;
	}

	private Vector2 joystickPosition = Vector2.zero;

	public Camera cam = new Camera();

	public new Vector2 inputVector;
}
