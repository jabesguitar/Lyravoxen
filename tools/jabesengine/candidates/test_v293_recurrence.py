import numpy as np
import pytest
from v293_recurrence import recurrence


def fixture():
    rng=np.random.default_rng(293)
    a=rng.random((12,100)); b=rng.random((8,100))
    a[:,40:56]=a[:,8:24]; b[:,40:56]=b[:,8:24]
    return a,b


def test_repeat():
    r=recurrence(fixture(),8,16,[8,40,72]); assert r['target_start']==40 and not r['projection_authority']

def test_self(): assert recurrence(fixture(),8,16,[8]) is None

def test_overlap(): assert recurrence(fixture(),8,16,[7,9,20]) is None

def test_no_repeat(): assert recurrence(fixture(),8,16,[72]) is None

def test_ambiguous():
    a,b=fixture(); a[:,72:88]=a[:,8:24]; b[:,72:88]=b[:,8:24]
    assert recurrence((a,b),8,16,[40,72]) is None

def test_dual_channel():
    a,b=fixture(); b[:,40:56]=b[:,72:88]; assert recurrence((a,b),8,16,[40]) is None

def test_heldout_half():
    a,b=fixture(); a[:,48:56]=a[:,80:88]; assert recurrence((a,b),8,16,[40]) is None

def test_silence():
    a,b=fixture(); a[:,40:56]=0; assert recurrence((a,b),8,16,[40]) is None

def test_constant():
    assert recurrence((np.ones((12,100)),np.ones((8,100))),8,16,[40]) is None

@pytest.mark.parametrize('value',[float('nan'),float('inf'),1e300,-1.])
def test_bad_values(value):
    a,b=fixture(); a[0,40]=value; assert recurrence((a,b),8,16,[40]) is None

def test_invalid_coordinates():
    assert recurrence(fixture(),8,16,[None,40]) is None

def test_deduplicate(): assert recurrence(fixture(),8,16,[40,40])['target_start']==40

def test_bounds(): assert recurrence(fixture(),8,16,[-1,100]) is None

def test_exclusion(): assert recurrence(fixture(),8,16,[40],exclusion=17) is None

def test_shape(): assert recurrence((np.ones((2,10)),np.ones((2,11))),0,8,[10]) is None

def test_shifted_tonality():
    a,b=fixture(); a[:,40:56]=np.roll(a[:,40:56],4,axis=0); assert recurrence((a,b),8,16,[40]) is None


def test_competitor_below_floor():
    a,b=fixture()
    # Distinct nearly equivalent repeat must still compete even below floor.
    a[:,72:88]=a[:,8:24]; b[:,72:88]=b[:,8:24]
    a[:,72:88]+=1.0; b[:,72:88]+=1.0
    r=recurrence((a,b),8,16,[40,72],floor=.99,margin=.20)
    assert r is None
