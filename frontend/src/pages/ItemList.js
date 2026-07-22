import React, { useEffect, useState } from "react";
import { getItems, deleteItem } from "../services/api";
import { useNavigate } from "react-router-dom";

import { AgGridReact } from "ag-grid-react";
import { ModuleRegistry, AllCommunityModule } from "ag-grid-community";
import "ag-grid-community/styles/ag-theme-alpine.css";

ModuleRegistry.registerModules([AllCommunityModule]);

function ItemList() {
  const [items, setItems] = useState([]);
  const navigate = useNavigate();

  useEffect(() => {
    fetchItems();
  }, []);

  const fetchItems = async () => {
    const res = await getItems();
    setItems(res.data || []);
  };

  const handleDelete = async (code) => {
    if (!window.confirm("Delete item?")) return;
    await deleteItem(code);
    fetchItems();
  };

  const columnDefs = [
    { field: "itemCode", headerName: "Code" },
    { field: "itemName", headerName: "Name" },
    { field: "categoryCode", headerName: "Category" },
    { field: "warrantyStartDate", headerName: "Start Date" },
    { field: "warrantyEndDate", headerName: "End Date" },
    { field: "itemType", headerName: "Type" },
    { field: "isActive", headerName: "Active" },

    {
      headerName: "Actions",
      cellRenderer: (params) => (
        <>
          <button onClick={() => navigate("/add", { state: params.data })}>
            Edit
          </button>

          <button onClick={() => handleDelete(params.data.itemCode)}>
            Delete
          </button>
        </>
      )
    }
  ];

  return (
    <div style={{ padding: "20px" }}>
      <h1>Item Management</h1>

      <button onClick={() => navigate("/add")}>+ Add Item</button>

      <div className="ag-theme-alpine" style={{ height: 500, marginTop: "10px" }}>
        <AgGridReact
          rowData={items}
          columnDefs={columnDefs}
          pagination
        />
      </div>
    </div>
  );
}

export default ItemList;