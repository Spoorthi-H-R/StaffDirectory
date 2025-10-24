import React, { useEffect, useState } from 'react';
import { apiFetch } from '../api';
import StaffForm from './StaffForm';

export default function StaffList({ token }){
  const [staffs, setStaffs] = useState([]);
  const [editing, setEditing] = useState(null);

  async function load(){
    try{
      const data = await apiFetch('/api/staffs','GET',null,token);
      setStaffs(data);
    }catch(e){ console.error(e); }
  }
  useEffect(()=>{ load(); }, []);

  async function del(id){
    if(!confirm('Delete?')) return;
    await apiFetch('/api/staffs/'+id,'DELETE',null,token);
    load();
  }

  return (<div>
    <h3>Staffs</h3>
    <StaffForm token={token} onSaved={()=>{ setEditing(null); load(); }} staff={editing} />
    {staffs.map(s=>(
      <div key={s.id} className="staff-item">
        <strong>{s.fullName}</strong> — {s.position} ({s.department})<br/>
        {s.email} | {s.phone}<br/>
        <button onClick={()=>setEditing(s)}>Edit</button>
        <button onClick={()=>del(s.id)}>Delete</button>
      </div>
    ))}
  </div>);
}
