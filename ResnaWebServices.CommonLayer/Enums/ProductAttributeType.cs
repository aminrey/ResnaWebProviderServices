namespace ResnaWebServices.CommonLayer.Enums;

/// <summary>
/// نوع ویژگی محصول
/// </summary>
public enum ProductAttributeType : byte
{
    /// <summary>
    /// لیست کشویی (یک انتخاب)
    /// </summary>
    Dropdown = 1,

    /// <summary>
    /// دکمه رادیویی (یک انتخاب)
    /// </summary>
    Radio = 2,

    /// <summary>
    /// چک‌باکس (چند انتخابی)
    /// </summary>
    Checkbox = 3,

    /// <summary>
    /// متن آزاد
    /// </summary>
    Text = 4,

    /// <summary>
    /// عدد
    /// </summary>
    Number = 5
}
