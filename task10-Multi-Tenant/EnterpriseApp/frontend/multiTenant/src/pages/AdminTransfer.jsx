import { useState } from "react";
import { transferDepartment } from "../services/departmentService";

const AdminTransfer = () => {
  const [form, setForm] = useState({
    userId: "",
    departmentId: "",
  });

  const handleSubmit = async (e) => {
    e.preventDefault();

    try {
      await transferDepartment(form);

      alert("Transferred Successfully");
    } catch (err) {
      alert(err.response?.data?.message);
    }
  };

  return (
    <div className="p-6">
      <form
        onSubmit={handleSubmit}
        className="bg-white p-6 shadow rounded w-96"
      >
        <h1 className="text-2xl font-bold mb-4">
          Transfer User
        </h1>

        <input
          placeholder="User Id"
          className="w-full border p-2 mb-3"
          onChange={(e) =>
            setForm({
              ...form,
              userId: e.target.value,
            })
          }
        />

        <input
          placeholder="Department Id"
          className="w-full border p-2 mb-3"
          onChange={(e) =>
            setForm({
              ...form,
              departmentId: e.target.value,
            })
          }
        />

        <button className="bg-green-500 text-white px-4 py-2 rounded w-full">
          Transfer
        </button>
      </form>
    </div>
  );
};

export default AdminTransfer;