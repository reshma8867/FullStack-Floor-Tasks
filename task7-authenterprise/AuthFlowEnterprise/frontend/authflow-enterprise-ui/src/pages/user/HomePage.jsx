function HomePage() {
  return (
    <div className="min-h-screen bg-gray-100 flex items-center justify-center">
      <div className="bg-white p-12 rounded-2xl shadow-2xl text-center">
        <h1 className="text-4xl font-bold text-blue-600 mb-4">
          Welcome User
        </h1>

        <p className="text-gray-600">
          You have successfully logged in.
        </p>
      </div>
    </div>
  );
}

export default HomePage;