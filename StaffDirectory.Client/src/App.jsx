import React, { useState } from 'react';
import Login from './components/Login';
import StaffList from './components/StaffList';

export default function App(){
  const [token, setToken] = useState(localStorage.getItem('token'));
  return (
    <div className="container">
      <h1>StaffDirectory Client</h1>
      {!token ? <Login onLogin={t=>{ setToken(t); localStorage.setItem('token', t); }} /> :
        <>
          <button onClick={()=>{ localStorage.removeItem('token'); setToken(null); }}>Logout</button>
          <StaffList token={token} />
        </>
      }
    </div>
  );
}
