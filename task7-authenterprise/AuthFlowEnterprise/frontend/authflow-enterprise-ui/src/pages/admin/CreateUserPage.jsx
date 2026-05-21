import { useForm } from "react-hook-form";
import { createUser } from "../../services/adminService";

function CreateUserPage() {
  const { register, handleSubmit, reset } = useForm();

  const onSubmit = async (data) => {
    try {
      await createUser(data);

      alert("User created successfully");

      reset();
    } catch (error) {
      alert(error.response?.data?.message);
    }
  };

  return (
    <div className="bg-white p-8 rounded-2xl shadow-xl max-w-2xl">
      <h2 className="text-2xl font-bold mb-6 text-blue-600">
        Create User
      </h2>

      <form onSubmit={handleSubmit(onSubmit)}>
        <div className="mb-5">
          <label className="block mb-2">Name</label>

          <input
            type="text"
            {...register("name")}
            className="w-full border rounded-lg px-4 py-3"
          />
        </div>

        <div className="mb-5">
          <label className="block mb-2">Email</label>

          <input
            type="email"
            {...register("email")}
            className="w-full border rounded-lg px-4 py-3"
          />
        </div>

        <div className="mb-6">
          <label className="block mb-2">Role</label>

          <select
            {...register("role")}
            className="w-full border rounded-lg px-4 py-3"
          >
            <option value="User">User</option>
            <option value="Admin">Admin</option>
          </select>
        </div>

        <button
          type="submit"
          className="bg-blue-600 hover:bg-blue-700 text-white px-6 py-3 rounded-lg"
        >
          Create User
        </button>
      </form>
    </div>
  );
}

export default CreateUserPage;