import React from "react";
import { useNavigate, useLocation } from "react-router-dom";
import { createItem, updateItem } from "../services/api";
import ItemForm from "../components/ItemForm";

function AddItem() {
  const navigate = useNavigate();
  const location = useLocation();

  const editData = location.state;

  const handleSubmit = async (data) => {
    try {
      const payload = {
        ItemCode: editData?.itemCode || "IT" + Math.floor(Math.random() * 100000),
        ItemName: data.itemName,
        CategoryCode: Number(data.categoryCode),
        WarrantyStartDate: data.warrantyStartDate,
        WarrantyEndDate: data.warrantyEndDate,
        ItemType: data.itemType || "P",
        IsActive: data.isActive || "Y"
      };

      console.log("SENDING:", payload);

      if (editData) {
        await updateItem(payload);
        alert("Updated successfully");
      } else {
        await createItem(payload);
        alert("Created successfully");
      }

      navigate("/");
    } catch (err) {
      console.error(err);
      alert(err?.response?.data || "Error");
    }
  };

  return (
    <div style={{ padding: "20px" }}>
      <h2>{editData ? "Edit Item" : "Add Item"}</h2>

      <ItemForm onSubmit={handleSubmit} initialData={editData} />
    </div>
  );
}

export default AddItem;