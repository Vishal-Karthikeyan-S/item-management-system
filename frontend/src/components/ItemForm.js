import React, { useState, useEffect } from "react";
import "../pages/itemForm.css";

function ItemForm({ onSubmit, initialData }) {

  const [form, setForm] = useState({
    itemName: "",
    categoryCode: "",
    warrantyStartDate: "",
    warrantyEndDate: "",
    itemType: "",
    isActive: "Y"
  });

  useEffect(() => {
    if (initialData) {
      setForm({
        itemName: initialData.itemName || "",
        categoryCode: initialData.categoryCode || "",
        warrantyStartDate: initialData.warrantyStartDate?.split("T")[0] || "",
        warrantyEndDate: initialData.warrantyEndDate?.split("T")[0] || "",
        itemType: initialData.itemType || "",
        isActive: initialData.isActive || "Y"
      });
    }
  }, [initialData]);

  const handleChange = (e) => {
    setForm({ ...form, [e.target.name]: e.target.value });
  };

  const handleSubmit = (e) => {
    e.preventDefault();

    // ✅ VALIDATION
    if (new Date(form.warrantyEndDate) <= new Date(form.warrantyStartDate)) {
      alert("End date must be greater than start date");
      return;
    }

    onSubmit(form);
  };

  return (
    <div className="container">
      <div className="card">

        <form onSubmit={handleSubmit}>

          {/* Item Name */}
          <div className="form-group">
            <input name="itemName" value={form.itemName} onChange={handleChange} placeholder=" " className="form-input" />
            <label className="form-label">Item Name</label>
          </div>

          {/* Category */}
          <div className="form-group">
            <input name="categoryCode" value={form.categoryCode} onChange={handleChange} placeholder=" " className="form-input" />
            <label className="form-label">Category Code</label>
          </div>

          {/* Start Date */}
          <div className="form-group">
            <input type="date" name="warrantyStartDate" value={form.warrantyStartDate} onChange={handleChange} className="form-input" />
            <label className="form-label">Start Date</label>
          </div>

          {/* End Date */}
          <div className="form-group">
            <input type="date" name="warrantyEndDate" value={form.warrantyEndDate} onChange={handleChange} className="form-input" />
            <label className="form-label">End Date</label>
          </div>

          {/* Item Type */}
          <div className="form-group">
            <input name="itemType" value={form.itemType} onChange={handleChange} placeholder=" " className="form-input" />
            <label className="form-label">Item Type</label>
          </div>

          {/* Active */}
          <div className="form-group">
            <select name="isActive" value={form.isActive} onChange={handleChange} className="form-input">
              <option value="Y">Active</option>
              <option value="N">Inactive</option>
            </select>
            <label className="form-label">Is Active</label>
          </div>

          <div className="btn-group">
            <button className="btn save-btn">Save</button>
            <button type="button" className="btn cancel-btn"
              onClick={() => setForm({})}>
              Cancel
            </button>
          </div>

        </form>
      </div>
    </div>
  );
}

export default ItemForm;