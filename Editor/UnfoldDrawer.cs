using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.Assertions;
using UnityEngine.UIElements;

namespace oldcbk.Unfold
{
	[CustomPropertyDrawer(typeof(UnfoldAttribute))]
	public class UnfoldDrawer: PropertyDrawer
	{
		public override VisualElement CreatePropertyGUI(SerializedProperty property)
		{
			PropertyField propField = new(property);
			void OnGeometryChanged(GeometryChangedEvent _)
			{
				propField.UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);
				var foldout = propField.Children().FirstOrDefault(child => child is Foldout) as Foldout;
				if (foldout != null)
				{
					foldout.value = true;
					var toggle = foldout.Q<Toggle>();
					Assert.IsNotNull(toggle);
					toggle.style.display = DisplayStyle.None;
					foldout.contentContainer.style.marginLeft = 0;
					foldout.contentContainer.tooltip = foldout.text;
					foldout.MarkDirtyRepaint();
				}
			}
			propField.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
			return propField;
		}
	}
}
