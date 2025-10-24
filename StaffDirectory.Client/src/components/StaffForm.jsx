import React, { useEffect, useState } from 'react';
import { apiFetch } from '../api';

export default function StaffForm({ token, onSaved, staff }){
  const [model, setModel] = useState({ fullName:'', position:'', department:'', email:'', phone:'' });
  useEffect(()=>{ if (staff) setModel(staff); else setModel({ fullName:'', position:'', department:'', email:'', phone:'' }); }, [staff]);

  async function save(){
    try{
      if (model.id) await apiFetch('/api/staffs/'+model.id,'PUT',model,token);
      else await apiFetch('/api/staffs','POST',model,token);
      onSaved();
    }catch(e){ alert('Save failed'); }
  }

  return (<div>
    <h4>{model.id ? 'Edit' : 'Add'} Staff</h4>
    <input placeholder="Full name" value={model.fullName} onChange={e=>setModel({...model, fullName: e.target.value})} /><br/>
    <input placeholder="Position" value={model.position} onChange={e=>setModel({...model, position: e.target.value})} /><br/>
    <input placeholder="Department" value={model.department} onChange={e=>setModel({...model, department: e.target.value})} /><br/>
    <input placeholder="Email" value={model.email} onChange={e=>setModel({...model, email: e.target.value})} /><br/>
    <input placeholder="Phone" value={model.phone} onChange={e=>setModel({...model, phone: e.target.value})} /><br/>
    <button onClick={save}>{model.id ? 'Update' : 'Create'}</button>
  </div>);
}
