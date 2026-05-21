import { useForm } from 'react-hook-form'; // Added quotes
import { useNavigate } from 'react-router-dom'; 
import { changePassword } from '../../services/authService';

function ChangePasswordPage() {
  const { register, handleSubmit } = useForm();
  const navigate = useNavigate();

  const onSubmit = async (data) => {
    try {
      await changePassword(data);
      const role = localStorage.getItem('role'); 
      
      if (role === 'Admin') { 
        navigate('/admin');
      } else {
        navigate('/home');
      }
    } catch (error) {
      alert(error.response?.data?.message || "An error occurred");
    }
  };

  return (
    <div className="min-h-screen flex items-center justify-center bg-gray-100">
      <div className="bg-white p-10 rounded-2xl shadow-2xl w-full max-w-md">
        <h1 className="text-3xl font-bold text-center text-blue-600 mb-8">
          Change Password
        </h1>
        
        <form onSubmit={handleSubmit(onSubmit)}>
          <div className="mb-5">
            <label className="block mb-2">Current Password</label>
            <input 
              type="password" 
              className="w-full p-2 border rounded"
              {...register("currentPassword", { required: true })} 
            />
          </div>

          <div className="mb-5">
            <label className="block mb-2">New Password</label>
            <input 
              type="password" 
              className="w-full p-2 border rounded"
              {...register("newPassword", { required: true })} 
            />
          </div>

          <button type="submit" className="w-full bg-blue-600 text-white py-3 rounded-lg">
            Update Password
          </button>
        </form>
      </div>
    </div>
  );
}

export default ChangePasswordPage;
