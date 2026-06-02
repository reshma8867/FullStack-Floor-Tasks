import { createContext, useContext, useEffect, useState } from 'react'
import { jwtDecode } from 'jwt-decode'

const AuthContext = createContext()

export const AuthProvider = ({ children }) => {
  const [user, setUser] = useState(null)

  useEffect(() => {
    const token = localStorage.getItem('token')

    if (token) {
      const decoded = jwtDecode(token)

      setUser({
        token,
        role:
          decoded[
            'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'
          ],
        userId:
          decoded[
            'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'
          ],
        email:
          decoded[
            'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'
          ]
      })
    }
  }, [])

  const login = (token) => {
    localStorage.setItem('token', token)

    const decoded = jwtDecode(token)

    setUser({
      token,
      role:
        decoded[
          'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'
        ],
      userId:
        decoded[
          'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'
        ],
      email:
        decoded[
          'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'
        ]
    })
  }

  const logout = () => {
    localStorage.removeItem('token')
    setUser(null)
  }

  return (
    <AuthContext.Provider value={{ user, login, logout }}>
      {children}
    </AuthContext.Provider>
  )
}

export const useAuth = () => useContext(AuthContext)