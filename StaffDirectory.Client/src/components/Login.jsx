import React, { useState } from 'react';
import { apiFetch } from '../api';

export default function Login({ onLogin }){
  const [user, setUser] = useState('user1');
  const [pass, setPass] = useState('password');
  const [msg, setMsg] = useState('');

  async function register(){
    try{
      await apiFetch('/api/auth/register','POST',{ username: user, password: pass });
      setMsg('Registered. You can now login.');
    }catch(e){ setMsg('Register failed'); }
  }

  async function login(){
    try{
      const res = await apiFetch('/api/auth/login','POST',{ username: user, password: pass });
      onLogin(res.token);
    }catch(e){ setMsg('Login failed'); }
  }

  return (<div>
    <h3>Login / Register</h3>
    <div>
      <input value={user} onChange={e=>setUser(e.target.value)} placeholder="username" />
      <input value={pass} onChange={e=>setPass(e.target.value)} placeholder="password" />
    </div>
    <div>
      <button onClick={login}>Login</button>
      <button onClick={register}>Register</button>
    </div>
    <div>{msg}</div>
  </div>);
}
